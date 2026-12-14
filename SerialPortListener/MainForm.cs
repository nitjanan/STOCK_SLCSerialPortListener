using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SerialPortListener.Serial;
using System.IO;
using System.Text.RegularExpressions;
using System.Runtime.Remoting.Messaging;
using Devart.Data.PostgreSql;
using static SerialPortListener.TableFromDB;
using System.Data.Odbc;
using Microsoft.VisualBasic;
using System.Threading.Tasks;
using System.Net.Http;
using Newtonsoft.Json;


namespace SerialPortListener
{

    public partial class MainForm : Form
    {
        SerialPortManager _spManager;
        private readonly object _rxLock = new object();
        private StringBuilder _rxBuffer = new StringBuilder();

        // Adapted from Master_Blue_1 (729a5379, 1eb017c1): require the incoming weight to hold
        // steady for WeightStableIntervalMs before a read button is clickable, so an operator
        // can't capture a value while the scale is still settling.
        private const int WeightStableIntervalMs = 5000;
        private System.Windows.Forms.Timer _weightStableTimer;
        private bool _weightIsStable = true;

        // ข้อความ/สีปกติของปุ่มอ่านน้ำหนัก จำไว้ตอนโหลดฟอร์มเพื่อคืนค่ากลับตอนน้ำหนักนิ่งแล้ว
        private const string WeightNotStableText = "รอน้ำหนักนิ่ง...";
        private static readonly Color WeightNotStableColor = Color.LightGray;
        private string _btReadInDefaultText;
        private Color _btReadInDefaultColor;
        private string _btReadOutDefaultText;
        private Color _btReadOutDefaultColor;
        private bool _btReadInBusinessEnabled = true;
        private bool _btReadOutBusinessEnabled = true;
        Datalayer dl;
        String strCalQ = "1.00";
        AutoCompleteStringCollection collCarTeam = new AutoCompleteStringCollection();
        bool isCheckedCash = false;
        bool isCheckedTrans = false;
        bool isCheckedCredit = false;
        bool isCheckedMill1 = false;
        bool isCheckedMill2 = false;
        bool isCheckedMill3 = false;
        bool isCheckedMillNo = false;
        bool isCheckedCleanStone = false;
        bool isCheckedCleanWater = false;
        bool isCheckedCleanNo = false;
        bool isCheckedSelfPick = false;
        bool isCheckedSendTo = false;

        // Populated by getSettingDefault(); reused by fillStoneCombo/fillMillCombo/fillSiteCombo
        // so the combo boxes and the id/name autocomplete boxes don't each re-query the same table.
        List<ComboboxValue> _stoneTypeCache;
        List<ComboboxValue> _millCache;
        List<ComboboxValue> _siteCache;

        class ComboboxValue
        {
            public string Id { get; private set; }
            public string Name { get; private set; }

            public ComboboxValue(string id, string name)
            {
                Id = id;
                Name = name;
            }

            public override string ToString()
            {
                return Name;
            }
        }

        public MainForm(string username, String firstname)
        {
            dl = new Datalayer();
            InitializeComponent();

            UserInitialization();

            setDefaultFromDB(username, firstname);

            getSettingDefault();

            // Default COM port reader to stop state on program launch
            ucBackup.CheckUpdateRequested += BtnCheckUpdate_Click;

            // เช็คอัพเดทแบบเงียบตอนเปิดโปรแกรม — ถ้าเชื่อมต่อ Server ไม่ได้ต้องไม่ทำให้ฟอร์มเปิดไม่ขึ้น
            // ใช้ BeginInvoke ให้รันหลังจากฟอร์มแสดงผลเสร็จแล้ว และไม่ await ใน constructor (fire-and-forget)
            this.Load += async (s, e) => await CheckForUpdateAsync(silent: true);

            // _spManager.StartListening();

            // Throttles UI updates from incoming serial data instead of restarting the port
            timerWeight.Interval = 200;
            timerWeight.Tick += timerWeight_Tick;

            // Start/Stop is controlled from ucHelp, which shares this MainForm's _spManager.
            // The tick handler no-ops when the buffer is empty, so it's safe to run always.
            timerWeight.Start();

            _weightStableTimer = new System.Windows.Forms.Timer();
            _weightStableTimer.Interval = WeightStableIntervalMs;
            _weightStableTimer.Tick += (s, e) =>
            {
                _weightStableTimer.Stop();
                _weightIsStable = true;
                RefreshReadButtonsEnabledState();
            };

            _btReadInDefaultText = btReadIn.Text;
            _btReadInDefaultColor = btReadIn.BackColor;
            _btReadOutDefaultText = btReadOut.Text;
            _btReadOutDefaultColor = btReadOut.BackColor;
        }

        // ปุ่ม "ตรวจสอบอัพเดท" อยู่ที่ ucBackup ; MainForm รับ event มาทำงานเพราะ logic ต้องใช้ dl, findBWS(), GetJwtToken()
        private async void BtnCheckUpdate_Click(object sender, EventArgs e)
        {
            ucBackup.CheckUpdateButtonEnabled = false;
            try
            {
                await CheckForUpdateAsync(silent: false);
            }
            finally
            {
                ucBackup.CheckUpdateButtonEnabled = true;
            }
        }

        // silent = true: เรียกตอนเปิดโปรแกรม — ถ้าต่อ Server ไม่ได้หรือเป็นเวอร์ชันล่าสุดอยู่แล้วจะไม่ขึ้น MessageBox กวนใจ
        // silent = false: เรียกจากปุ่ม "ตรวจสอบอัพเดท" — แจ้งผลทุกกรณี
        // ทุก exception ถูกดักไว้ในนี้ทั้งหมด เพื่อไม่ให้ปัญหาการเช็คอัพเดทกระทบการเปิดฟอร์มหลักของโปรแกรม
        private async Task CheckForUpdateAsync(bool silent)
        {
            try
            {
                string baseUrl = getBaseApi(1, 1);
                string apiUsername = getBaseApi(2, 1);
                string apiPassword = getBaseApi(3, 1);

                if (string.IsNullOrWhiteSpace(baseUrl))
                {
                    if (!silent)
                    {
                        MessageBox.Show("ไม่สามารถเชื่อมต่อ Server เพื่อเช็คอัพเดทได้\r\n\r\nสาเหตุ: ไม่พบ url ใน base_api id = 3 / 1 (หรืออ่านจาก database ไม่ได้)",
                            "เช็คอัพเดท", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                using (HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) })
                {
                    string accessToken = null;
                    string loginError = null;
                    try
                    {
                        // ไม่ใช้ GetJwtToken() เพราะกลืน error หมด ทำให้ไม่รู้ว่าเชื่อมต่อไม่ได้เพราะอะไร
                        string loginJson = JsonConvert.SerializeObject(new { username = apiUsername, password = apiPassword });
                        HttpResponseMessage jwtResponse = await client.PostAsync(
                            $"{baseUrl.TrimEnd('/')}/jwt/create/",
                            new StringContent(loginJson, Encoding.UTF8, "application/json"));
                        string jwtBody = await jwtResponse.Content.ReadAsStringAsync();
                        if (jwtResponse.IsSuccessStatusCode)
                            accessToken = Newtonsoft.Json.Linq.JObject.Parse(jwtBody)["access"]?.ToString();
                        else
                            loginError = $"login ไม่ผ่าน (HTTP {(int)jwtResponse.StatusCode}) {Truncate(jwtBody, 200)}";
                    }
                    catch (Exception loginEx)
                    {
                        loginError = DescribeHttpError(loginEx);
                    }

                    if (string.IsNullOrEmpty(accessToken))
                    {
                        if (!silent)
                        {
                            MessageBox.Show("ไม่สามารถเชื่อมต่อ Server เพื่อเช็คอัพเดทได้\r\n\r\nServer: " + baseUrl +
                                "\r\nสาเหตุ: " + (loginError ?? "ไม่ได้รับ access token"), "เช็คอัพเดท",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        return;
                    }

                    AppReleaseInfo release = await AppUpdateService.GetLatestReleaseAsync(client, baseUrl, accessToken, weightStationCode: findBWS());
                    Version currentVersion = AppUpdateService.CurrentVersion;

                    if (release == null || !AppUpdateService.IsNewerVersion(release.version, currentVersion))
                    {
                        if (!silent)
                        {
                            MessageBox.Show($"คุณใช้เวอร์ชันล่าสุดแล้ว ({currentVersion})", "เช็คอัพเดท",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        return;
                    }

                    string message = $"พบเวอร์ชันใหม่ {release.version}\r\n\r\n{release.release_notes}\r\n\r\nต้องการดาวน์โหลดและติดตั้งตอนนี้หรือไม่?";
                    DialogResult confirm = MessageBox.Show(message, "พบอัพเดทใหม่",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes)
                        return;

                    string installerPath = await AppUpdateService.DownloadInstallerAsync(client, release, baseUrl);

                    bool sqlApplied = false;
                    if (!string.IsNullOrEmpty(release.sql_script_url))
                    {
                        dl.connect();
                        try
                        {
                            sqlApplied = await AppUpdateService.DownloadAndRunSqlScriptAsync(client, release, baseUrl, dl.sqlConn());
                        }
                        finally
                        {
                            dl.close();
                        }
                    }

                    await AppUpdateService.LogUpdateAsync(
                        client, baseUrl, accessToken, Environment.MachineName,
                        currentVersion.ToString(), release.version, true, findBWS(), sqlApplied);

                    AppUpdateService.RunInstallerAndExit(installerPath);
                }
            }
            catch (Exception ex)
            {
                if (!silent)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดระหว่างเช็ค/ติดตั้งอัพเดท: " + DescribeHttpError(ex), "เช็คอัพเดท",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                ucBackup.CheckUpdateButtonEnabled = true;
            }
        }

        // HttpClient บอกแค่ "An error occurred while sending the request." ให้เอาสาเหตุชั้นในสุดมาแสดง
        private static string DescribeHttpError(Exception ex)
        {
            if (ex is TaskCanceledException)
                return "เซิร์ฟเวอร์ไม่ตอบกลับภายในเวลาที่กำหนด (timeout)";
            Exception inner = ex;
            while (inner.InnerException != null)
                inner = inner.InnerException;
            if (ex is HttpRequestException && inner != ex)
                return "เชื่อมต่อเซิร์ฟเวอร์ไม่ได้ (" + inner.Message + ")";
            return ex.Message;
        }

        private static string Truncate(string s, int max)
        {
            if (string.IsNullOrEmpty(s) || s.Length <= max)
                return s;
            return s.Substring(0, max) + "...";
        }

        private async Task<string> GetJwtToken(HttpClient client, string baseUrl, string username, string password)
        {
            try
            {
                string jwtUrl = $"{baseUrl}/jwt/create/";

                var loginData = new
                {
                    username = username,
                    password = password
                };

                string loginJson =
                    JsonConvert.SerializeObject(loginData);

                var loginContent =
                    new StringContent(
                        loginJson,
                        Encoding.UTF8,
                        "application/json"
                    );

                HttpResponseMessage jwtResponse =
                    await client.PostAsync(jwtUrl, loginContent);

                if (!jwtResponse.IsSuccessStatusCode)
                {
                    string jwtError =
                        await jwtResponse.Content.ReadAsStringAsync();

                    return null;
                }

                string jwtResult =
                    await jwtResponse.Content.ReadAsStringAsync();

                dynamic jwtObj =
                    JsonConvert.DeserializeObject(jwtResult);

                return jwtObj.access.ToString();
            }
            catch (Exception)
            {
                return null;
            }
        }

        private string findBWS()
        {
            string code = "";
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT code FROM base_weight_station WHERE base_weight_station_id = 1";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    code = reader["code"].ToString();
                }
            }
            catch (Exception)
            {

            }
            dl.close();

            return code;
        }

        private string getBaseApi(int mode, int base_api_id)
        {
            string url = "";
            string username = "";
            string password = "";
            string comp_code = "";
            string token = "";

            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            // web app กลาง : id = 1 -> ใช้ id = 3 ถ้าต่อได้ ไม่งั้นใช้ id = 1 (ดู WebAppApi.cs)
            if (base_api_id == WebAppApi.FallbackId)
                base_api_id = WebAppApi.Id;
            pgCommand.CommandText = "SELECT url, username, password, comp_code, token FROM base_api where id = " + base_api_id;
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    url = reader["url"].ToString();
                    username = reader["username"].ToString();
                    password = reader["password"].ToString();
                    comp_code = reader["comp_code"].ToString();
                    token = reader["token"].ToString();
                }
            }
            catch (Exception)
            {

            }
            dl.close();

            if (mode.Equals(1))
                return url;
            else if (mode.Equals(2))
                return username;
            else if (mode.Equals(3))
                return password;
            else if (mode.Equals(4))
                return comp_code;
            else if (mode.Equals(5))
                return token;
            else
                return "";
        }

        public void getSettingDefault()
        {
            lbCompanyCode.Text = Company.Code;

            // เปิดการเชื่อมต่อไว้ครั้งเดียวคร่อมทุกคำสั่งด้านล่าง แทนที่จะเปิด-ปิดใหม่ทุกคำสั่ง (เดิม 11 รอบ)
            // ช่วยให้หน้า MainForm โหลดเร็วขึ้นมาก เพราะไม่ต้องเสียเวลาเปิด/ปิด connection ซ้ำๆ ตอนเปิดโปรแกรม
            // แต่ละเมธอดด้านล่างยังเรียก dl.connect()/dl.close() ของตัวเองตามเดิม (ปลอดภัย เพราะเรียกซ้อนกันได้แล้ว)
            dl.connect();
            try
            {
                /* autoComplete ผู้ตัก */
                autoCompleteSettingPair(tbScoopId, "รหัสผู้ตัก", tbScoopName, "ชื่อผู้ตัก", "base_scoop", "where company = '" + Company.Code + "'");

                /* autoComplete ผู้ชั่ง */
                autoCompleteSettingPair(tbScaleId, "username", tbScaleName, "firstname", "users", "");

                /* autoComplete ผู้อนุมัติ */
                autoCompleteSettingPair(tbApproveId, "รหัสผู้อนุมัติจ่าย", tbApproveName, "ชื่อผู้อนุมัติจ่าย", "base_approve", "");

                /* autoComplete จังหวัด */
                autoCompleteSetting(tbCarCity, "ชื่อจังหวัด", "base_car_city");

                /* autoComplete ลูกค้า */
                autoCompleteSettingPair(tbCustomerId, "รหัสลูกค้า", tbCustomerName, "ชื่อลูกค้า", "base_customer", "where weight_type = 2 or weight_type = 3");

                /* autoComplete ผู้ขับ */
                autoCompleteSettingPair(tbDriverId, "รหัสผู้ขับ", tbDriverName, "ชื่อผู้ขับ", "base_driver", "where company = '" + Company.Code + "'");

                autoCompleteSettingPair(tbMillId, "รหัสโรงโม่", tbMillName, "ชื่อโรงโม่", "base_mill", "where weight_type = 2 or weight_type = 3", rows => _millCache = rows);

                autoCompleteSettingPair(tbSiteId, "base_site_id", tbSiteName, "base_site_name", "base_site", "where weight_type = 2 or weight_type = 3", rows => _siteCache = rows);

                autoCompleteSettingPair(tbStoneTypeId, "รหัสหิน", tbStoneTypeName, "ชื่อหิน", "base_stone_type", "where inactive = false", rows => _stoneTypeCache = rows);

                /* autoComplete ทะเบียนรถ */
                autoCompleteSettingPair(tbCarLicenseId, "รหัสทะเบียนรถ", tbCarLicense, "ชื่อทะเบียนรถ", "base_car_registration", "where company = '" + Company.Code + "'");

                Weight.CustomerAddress = getPrintFromDB("base_customer", "ที่อยู่", "รหัสลูกค้า", tbCustomerId.Text);
            }
            finally
            {
                dl.close();
            }

            tbWeigtData.Enter += (s, e) => { tbWeigtData.Parent.Focus(); };

        }
        public void EnableWeightInAndOut()
        {
            _btReadInBusinessEnabled = true;
            _btReadOutBusinessEnabled = true;
            RefreshReadButtonsEnabledState();
        }

        public void disableReadWeightIn() {
            _btReadInBusinessEnabled = false;
            RefreshReadButtonsEnabledState();
        }

        public void disableReadWeightOut() {
            _btReadOutBusinessEnabled = false;
            RefreshReadButtonsEnabledState();
        }

        // Adapted from Master_Blue_1: effective button state is always business-state AND
        // weight-stability, so neither concern has to know about the other at call sites.
        private void RefreshReadButtonsEnabledState()
        {
            btReadIn.Enabled = _btReadInBusinessEnabled && _weightIsStable;
            btReadOut.Enabled = _btReadOutBusinessEnabled && _weightIsStable;

            // ตอนน้ำหนักยังไม่นิ่ง (แต่ถ้านิ่งแล้วจะกดปุ่มนี้ได้) ให้เปลี่ยนข้อความ/สีปุ่มบอกให้รอ
            // ถ้าปุ่มถูกปิดด้วยเหตุผลทางธุรกิจอยู่แล้ว (เช่น อ่านไปแล้ว) ให้คงข้อความ/สีเดิมไว้ ไม่ใช่ข้อความรอ
            if (_btReadInBusinessEnabled && !_weightIsStable)
            {
                btReadIn.Text = WeightNotStableText;
                btReadIn.BackColor = WeightNotStableColor;
            }
            else
            {
                btReadIn.Text = _btReadInDefaultText;
                btReadIn.BackColor = _btReadInDefaultColor;
            }

            if (_btReadOutBusinessEnabled && !_weightIsStable)
            {
                btReadOut.Text = WeightNotStableText;
                btReadOut.BackColor = WeightNotStableColor;
            }
            else
            {
                btReadOut.Text = _btReadOutDefaultText;
                btReadOut.BackColor = _btReadOutDefaultColor;
            }
        }

        public void resetMainForm() {
            tbId.Text = "";
            tbDocNum.Text = "";
            rbMill1.Checked = false;
            rbMill2.Checked = false;
            rbMill3.Checked = false;
            rbMillNo.Checked = false;
            rbCash.Checked = false;
            rbCredit.Checked = false;
            rbTrans.Checked = false;
            rbVat.Checked = false;
            cbbStoneType.Text = "";
            cbbStoneColor.Text = "";
            cbbTransport.Text = "";
            tbRefNum.Text = "";
            tbCustomerId.Text = "";
            tbCustomerName.Text = "";
            tbCarLicense.Text = "";
            tbCarCity.Text = "";
            tbDriverName.Text = "";
            tbCarLicenseId.Text = "";
            tbDriverId.Text = "";

            tbStoneTypeId.Text = "";
            tbStoneTypeName.Text = "";
            tbMillId.Text = "";
            tbMillName.Text = "";
            tbSiteId.Text = "";
            tbSiteName.Text = "";

            tbScaleId.Text = Globals.Username;
            tbScaleName.Text = Globals.Firstname;
            
            tbScoopId.Text = "";
            tbScoopName.Text = "";
            tbWeightIn.Text = "0.00";
            tbWeightOut.Text = "0.00";
            tbWeightTotal.Text = "0.00";
            tbPricePerTon.Text = "0.00";
            tbAmountVat.Text = "0.00";
            tbAmount.Text = "0.00";
            tbShipCost.Text = "0.00";
            tbAmount.Text = "0.00";
            tbVat.Text = "0.00";
            tbApproveId.Text = "";
            tbApproveName.Text = "";
            dtDate.Text = DateTime.Now.ToShortDateString();
            dtWeightInDate.Text = DateTime.Now.ToShortDateString();
            dtWeightOutDate.Text = DateTime.Now.ToShortDateString();
            dtWeightInTime.Text = DateTime.Now.ToShortTimeString();
            dtWeightOutTime.Text = DateTime.Now.ToShortTimeString();
            tbQ.Text = "0.00";
            rbbNonVat.Checked = false;
            rbbVat.Checked = false;
            rbCleanStone.Checked = false;
            rbCleanWater.Checked = false;
            rbCleanNo.Checked = false;
            tbSite.Text = "";
            tbCarTeam.Text = "";
            cbbMill.Text = "";
            cbbSite.Text = "";
            tbNote.Text = "";
            fillStoneCombo();
            fillMillCombo();
            fillSiteCombo();
            calculatenumQ();

            disableBtAfterRead(0);
            _noWeightInWarnedCar = null;

            //if user admin enable all
            if (Globals.isPermissionTop())
                disableBtAfterRead(3);
            if (Globals.isPermissionEditWeight())
                disableBtAfterRead(999);
        }

        public void getAndSetFirstUser()
        {

            //เพิ่ม combobox
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM users ORDER BY users_id asc LIMIT 1";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    tbScaleId.Text = reader["username"].ToString();
                    tbScaleName.Text = reader["firstname"].ToString();
                }
            }
            catch (Exception)
            {

            }
            dl.close();
        }

        public void runningDocNumber() {
            Boolean IsnewYear = false;
            string todayYear = DateTime.Now.ToString("yyyy");

            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public.seq_doc_num where run_year = '"+ todayYear + "' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                if (reader.Read())
                {
                    int rdNum = Convert.ToInt32(reader["run_number"].ToString());
                    rdNum++;
                    int lengthRdNum = reader["run_number"].ToString().Length;
                    string format = "D" + lengthRdNum.ToString();
                    tbDocNum.Text = rdNum.ToString(format);
                }
                else
                {
                    IsnewYear = true;
                }
            }
            catch (Exception)
            {
            }
            dl.close();

            if (IsnewYear)
                generateNewSeqNumber();

        }

        private void generateNewSeqNumber() {
            string todayYear = DateTime.Now.ToString("yyyy");
            string runningNumber = "000000";
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "INSERT INTO public.seq_doc_num (run_number, run_year) " +
                    "VALUES ('" + runningNumber + "', '" + todayYear + "') ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
            }
            catch (Exception) { 
            }
            dl.close();

            //แก้ใน form
            int rdNumNew = Convert.ToInt32(runningNumber);
            rdNumNew++;
            int lengthRdNum = runningNumber.ToString().Length;
            string format = "D" + lengthRdNum.ToString();
            tbDocNum.Text = rdNumNew.ToString(format);
        }

        public void checkDocNumEmty()
        {
            if (tbDocNum.Text == "")
            {
                tbDocNum.Enabled = true;
            }
        }

        private void fillStoneCombo() {
            //ล้างก่อน
            cbbStoneType.Items.Clear();
            //เพิ่ม combobox
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public.base_stone_type where inactive = false ";
            if (_stoneTypeCache != null)
            {
                cbbStoneType.Items.AddRange(_stoneTypeCache.ToArray());
                return;
            }
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read()) {
                    string id = reader["รหัสหิน"].ToString();
                    string des = reader["ชื่อหิน"].ToString();
                    cbbStoneType.Items.Add(new ComboboxValue(id, des));
                }
            }
            catch (Exception) {

            }
            dl.close();
        }

        private void fillMillCombo()
        {
            //ล้างก่อน
            cbbMill.Items.Clear();
            if (_millCache != null)
            {
                cbbMill.Items.AddRange(_millCache.ToArray());
                return;
            }
            //เพิ่ม combobox
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public.base_mill where weight_type = 2 or weight_type = 3";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string id = reader["รหัสโรงโม่"].ToString();
                    string des = reader["ชื่อโรงโม่"].ToString();
                    cbbMill.Items.Add(new ComboboxValue(id, des));
                }
            }
            catch (Exception)
            {

            }
            dl.close();
        }

        private void fillSiteCombo()
        {
            //ล้างก่อน
            cbbSite.Items.Clear();
            if (_siteCache != null)
            {
                cbbSite.Items.AddRange(_siteCache.ToArray());
                return;
            }
            //เพิ่ม combobox
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT base_site_id, base_site_name FROM public.base_site where weight_type = 2 or weight_type = 3";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string id = reader["base_site_id"].ToString();
                    string des = reader["base_site_name"].ToString();
                    cbbSite.Items.Add(new ComboboxValue(id, des));
                }
            }
            catch (Exception)
            {

            }
            dl.close();
        }

        //เรียกจาก TableFromDB
        public void AfterGetDataFromTable() {
            ucTruck.Hide();
            ucReport.Hide();
            ucHelp.Hide();
            ucSetting.Hide();
        }

        public void setDataFromClassTableFromDB(DataToUpdate data) {
            tbId.Text = data.id;
            dtDate.Text = data.date;
            tbDocNum.Text = data.docNum;
            tbCarLicense.Text = data.carLicense;
            tbCarCity.Text = data.carCity;
            tbDriverName.Text = data.driverName;
            tbCustomerId.Text = data.customerId;
            tbCustomerName.Text = data.customerName;
            tbWeightIn.Text = tonTokg(data.weightIn);
            tbWeightOut.Text = tonTokg(data.weightOut);
            tbWeightTotal.Text = tonTokg(data.weightTotal);
            tbRefNum.Text = data.refNum;
            tbScaleId.Text = data.scaleId;
            tbScaleName.Text = data.scaleName;
            tbScoopId.Text = data.scoopId;
            tbScoopName.Text = data.scoopName;
            tbPricePerTon.Text = numberFormat(data.pricePerTon, 2);
            tbAmountVat.Text = numberFormat(data.amountVat, 2);
            tbAmount.Text = numberFormat(data.amount, 2);
            tbShipCost.Text = data.shipCost;
            dtWeightInDate.Text = data.weightInDate;
            dtWeightInTime.Text = data.weightInTime;
            if (tbWeightOut.Text == "0.00")
            {
                dtWeightOutDate.Text = DateTime.Now.ToShortDateString();
                dtWeightOutTime.Text = DateTime.Now.ToShortTimeString();
                _btReadOutBusinessEnabled = true;
                RefreshReadButtonsEnabledState();
            }
            else {
                dtWeightOutDate.Text = data.weightOutDate;
                dtWeightOutTime.Text = data.weightOutTime;
                //disable after read out
                disableBtAfterRead(2);
            }
            tbStoneTypeId.Text = data.stoneTypeId;
            tbStoneTypeName.Text = data.stoneType;

            tbQ.Text = numberFormat(data.q,2);
            tbApproveId.Text = data.approveId;
            tbApproveName.Text = data.approveName;
            cbbStoneColor.Text = data.stoneColor;
            cbbTransport.Text = data.transport;
            tbCarTeam.Text = data.team;
            tbCarLicenseId.Text = data.carLicenseId;
            tbDriverId.Text = data.driverId;

            tbSiteId.Text = data.siteId;//111111111111
            tbSiteName.Text = data.site;//111111111111

            tbMillId.Text = data.millId;//111111111111
            tbMillName.Text = data.mill;//111111111111
            tbNote.Text = data.note;//111111111111

            //setDataMillToRB(data.mill);
            setDataPayToRB(data.payType);
            setDataVatToRB(data.vatType);
            setDataCleanToRB(data.clean);

            AfterGetDataFromTable();

            //disable after read in
            disableBtAfterRead(1);

            //if user admin enable all
            if (Globals.isPermissionEditWeight())
            {
                disableBtAfterRead(999);
            }

            rbWeightOut.Checked = true;
        }

        private string tonTokg(string tonStr)
        {
            double tmp = Convert.ToDouble(tonStr);
            double deci = tmp * 1000;
            string str = deci.ToString("#,##0.00");
            return str;
        }

        private string numberFormat(string numStr, int format)
        {
            double deci = Convert.ToDouble(numStr);
            string str = "";
            if (format == 1)
                str = deci.ToString();
            else if (format == 2)
                str = deci.ToString("#,##0.00");
            return str;
        }

        private void setDataMillToRB(string dataMill) {
            if (dataMill.Equals("โรงโม่ 1"))
                rbMill1.Checked = true;
            else if (dataMill.Equals("โรงโม่ 2"))
                rbMill2.Checked = true;
            else if (dataMill.Equals("โรงโม่ 3"))
                rbMill3.Checked = true;
            else if (dataMill.Equals("ไม่มี"))
                rbMillNo.Checked = true;
        }
        private void setDataPayToRB(string dataPay)
        {
            if (dataPay.Equals("เงินสด"))
                rbCash.Checked = true;
            else if (dataPay.Equals("เงินเชื่อ"))
                rbCredit.Checked = true;
            else if (dataPay.Equals("เงินโอน"))
                rbTrans.Checked = true;
            else if (dataPay.Equals("Vat"))
                rbVat.Checked = true;
        }

        private void setDataVatToRB(string dataVat)
        {
            if (dataVat.Equals("ไม่รวมภาษี"))
                rbbVat.Checked = true;
            else if (dataVat.Equals("รวมภาษี"))
                rbbNonVat.Checked = true;
        }

        private void setDataCleanToRB(string dataClean)
        {
            if (dataClean.Equals("ล้างหิน"))
                rbCleanStone.Checked = true;
            else if (dataClean.Equals("สเปรย์น้ำ"))
                rbCleanWater.Checked = true;
            else if (dataClean.Equals("ไม่มี"))
                rbCleanNo.Checked = true;
        }

        private void setDefaultFromDB(string username, String firstname)
        {
            btMenu2.BackColor = Color.Thistle;
            btMenu3.BackColor = Color.Thistle;
            btMenu4.BackColor = Color.Thistle;
            btMenu5.BackColor = Color.Thistle;
            ucTruck.Show();
            ucReport.Hide();
            ucHelp.Hide();
            ucSetting.Hide();
            ucBackup.Hide();
            ucTruck.BringToFront();

            tbScaleId.Text = username;
            tbScaleName.Text = firstname;

            if (Globals.isPermissionSales()) {
                btMenu1.Enabled = false;
                btMenu3.Enabled = false;
            }

            if (!Globals.isPermissionAddSetting())
            {
                btMenu3.Enabled = false;
                btLoadCustomer.Enabled = false;
            }

        }

        private void MainForm_Load(object sender, EventArgs e)
        {


        }

        private void UserInitialization()
        {
            //Serial Port
            _spManager = new SerialPortManager();
            SerialSettings mySerialSettings = _spManager.CurrentSerialSettings;
            serialSettingsBindingSource.DataSource = mySerialSettings;
            /*
            portNameComboBox.DataSource = mySerialSettings.PortNameCollection;
            baudRateComboBox.DataSource = mySerialSettings.BaudRateCollection;
            dataBitsComboBox.DataSource = mySerialSettings.DataBitsCollection;
            parityComboBox.DataSource = Enum.GetValues(typeof(System.IO.Ports.Parity));
            stopBitsComboBox.DataSource = Enum.GetValues(typeof(System.IO.Ports.StopBits));
            */

            ucHelp.SetSerialPortManager(_spManager);

            _spManager.NewSerialDataRecieved += new EventHandler<SerialDataEventArgs>(_spManager_NewSerialDataRecieved);
            this.FormClosing += new FormClosingEventHandler(MainForm_FormClosing);

            // ส่งข้อมูลชั่งขึ้นตาราง mirror บน web app ตลอดวัน ไว้กู้เมื่อ local DB เสีย
            WeightMirrorSync.Start();

        }


        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            WeightMirrorSync.Stop();
            if (_spManager != null)
            {
                _spManager.Dispose();
            }
            _weightStableTimer?.Dispose();
        }

        // Runs on the SerialPort's background thread. Only buffers data - no UI access here,
        // so a burst of fast-arriving data can't flood the UI thread's Invoke queue.
        void _spManager_NewSerialDataRecieved(object sender, SerialDataEventArgs e)
        {
            try
            {
                string str = Encoding.ASCII.GetString(e.Data);
                lock (_rxLock)
                {
                    _rxBuffer.Append(str);
                }
            }
            catch (Exception)
            {
            }
        }

        private void btRead_Click(object sender, EventArgs e)
        {
            if (!_weightIsStable)
                return;

            try
            {
                _spManager.StopListening();

                /*
                int length = tbData.Text.Length;
                string substring = tbData.Text.Substring(length - 15, 7);
                tbWeightIn.Text = Regex.Match(substring, @"\d+").Value;
                tbData.Text = "";
                */

                tbWeightIn.Text = numberFormat(tbWeigtData.Text, 2);

                calculateWeight();
                _spManager.StartListening();

                dtWeightInTime.Text = DateTime.Now.ToShortTimeString();

                //disable after read in
                if (!Globals.isPermissionTop())
                    disableBtAfterRead(1);
            }
            catch (Exception) {
            }
        }

        /* 
         * mode 0 -> enable all
         * mode 1 -> disable after read in
         * mode 2 -> disable after read out
         */
        private void disableBtAfterRead(int mode) {
            if (mode.Equals(0))
            {
                tbCarLicense.Enabled = true;
                tbCarLicenseId.Enabled = true;
                tbCarCity.Enabled = true;

                tbWeightIn.Enabled = false;

            }
            else if (mode.Equals(1))
            {
                disableReadWeightIn();
                dtWeightInDate.Enabled = false;
                dtWeightInTime.Enabled = false;

                if (!checkZeroStr(tbWeightIn.Text))
                    tbWeightIn.Enabled = false;
                if (!checkEmptyTB(tbCarLicense))
                {
                    tbCarLicenseId.Enabled = false;
                    tbCarLicense.Enabled = false;
                    tbCarCity.Enabled = false;
                }
            }
            else if (mode.Equals(2))
            {
                disableReadWeightOut();
                dtWeightOutDate.Enabled = false;
                dtWeightOutTime.Enabled = false;

                tbWeightOut.Enabled = false;
                tbWeightOut.Enabled = false;
                tbWeightTotal.Enabled = false;
                tbQ.Enabled = false;
            }
            else if (mode.Equals(3))//open all admin add
            {
                tbWeightIn.Enabled = true;
                tbWeightOut.Enabled = true;
                tbWeightTotal.Enabled = false;
                tbQ.Enabled = true;
            }
            else if (mode.Equals(4))//disable all
            {
                dtWeightInDate.Enabled = false;
                dtWeightInTime.Enabled = false;

                dtWeightOutDate.Enabled = false;
                dtWeightOutTime.Enabled = false;

                tbWeightIn.Enabled = false;
                tbWeightOut.Enabled = false;
                tbWeightTotal.Enabled = false;
                tbQ.Enabled = false;
            }

            else if (mode.Equals(999)) {
                tbWeightIn.Enabled = true;
                tbWeightOut.Enabled = true;
                tbWeightTotal.Enabled = true;
                tbQ.Enabled = true;

                tbCarLicense.Enabled = true;
                tbCarCity.Enabled = true;

                dtWeightInTime.Enabled = true;
                dtWeightOutTime.Enabled = true;
            }
        }

        private Boolean checkEmptyTB(TextBox tb)
        {
            return string.IsNullOrEmpty(tb.Text) == true ? true : false;
        }



        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btMenu1_Click(object sender, EventArgs e)
        {
            btMenu1.BackColor = Color.White;
            btMenu2.BackColor = Color.Thistle;
            btMenu3.BackColor = Color.Thistle;
            btMenu4.BackColor = Color.Thistle;
            btMenu5.BackColor = Color.Thistle;
            /*
            ucTruck.Show();
            ucReport.Hide();
            ucHelp.Hide();
            ucSetting.Hide();
            ucBackup.Hide();
            ucTruck.BringToFront();
            
            TableFromDB mf = new TableFromDB(this);
            mf.ShowDialog();
            */
            clickWeightIn();

        }

        private void btMenu2_Click(object sender, EventArgs e)
        {
            btMenu2.BackColor = Color.White;
            btMenu1.BackColor = Color.Thistle;
            btMenu3.BackColor = Color.Thistle;
            btMenu4.BackColor = Color.Thistle;
            btMenu5.BackColor = Color.Thistle;

            ucTruck.Hide();
            ucHelp.Hide();
            ucSetting.Hide();
            ucBackup.Hide();
            ucReport.BringToFront();
            Utils.ShowWithFade(ucReport);

        }
        private void btMenu3_Click(object sender, EventArgs e)
        {
            btMenu3.BackColor = Color.White;
            btMenu1.BackColor = Color.Thistle;
            btMenu2.BackColor = Color.Thistle;
            btMenu4.BackColor = Color.Thistle;
            btMenu5.BackColor = Color.Thistle;

            ucReport.Hide();
            ucHelp.Hide();
            ucTruck.Hide();
            ucBackup.Hide();
            ucSetting.BringToFront();
            Utils.ShowWithFade(ucSetting);
        }
        private void btMenu4_Click(object sender, EventArgs e)
        {
            btMenu4.BackColor = Color.White;
            btMenu1.BackColor = Color.Thistle;
            btMenu2.BackColor = Color.Thistle;
            btMenu3.BackColor = Color.Thistle;
            btMenu5.BackColor = Color.Thistle;

            ucTruck.Hide();
            ucReport.Hide();
            ucSetting.Hide();
            ucBackup.Hide();
            ucHelp.BringToFront();
            Utils.ShowWithFade(ucHelp);
        }

        private void btMenu5_Click(object sender, EventArgs e)
        {
            btMenu5.BackColor = Color.White;
            btMenu1.BackColor = Color.Thistle;
            btMenu2.BackColor = Color.Thistle;
            btMenu3.BackColor = Color.Thistle;
            btMenu4.BackColor = Color.Thistle;

            ucHelp.Hide();
            ucTruck.Hide();
            ucReport.Hide();
            ucSetting.Hide();
            ucBackup.BringToFront();
            Utils.ShowWithFade(ucBackup);
        }



        private void pnHelp_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ucHelp_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btReadOut_Click(object sender, EventArgs e)
        {
            if (!_weightIsStable)
                return;

            try {
                _spManager.StopListening();

                /*
                int length = tbData.Text.Length;
                string substring = tbData.Text.Substring(length - 15, 7);
                tbWeightOut.Text = Regex.Match(substring, @"\d+").Value;
                */
                tbWeightOut.Text = numberFormat(tbWeigtData.Text, 2);

                calculateWeight();
                _spManager.StartListening();

                dtWeightOutTime.Text = DateTime.Now.ToShortTimeString();

                //disable after read out
                if (!Globals.isPermissionTop())
                    disableBtAfterRead(2);
            }
            catch (Exception) {
            }
        }

        private void calculateWeight() {
            string weightIn = tbWeightIn.Text;
            string weightOut = tbWeightOut.Text;
            double numWeightIn = 0;
            double numWeightOut = 0;

            if (weightIn != "" && weightIn != null && weightOut != "" && weightOut != null) {
                try {

                    numWeightIn = Convert.ToDouble(weightIn);
                    numWeightOut = Convert.ToDouble(weightOut);
                    double numWeight = 0;
                    if (numWeightIn > numWeightOut)
                        numWeight = numWeightIn - numWeightOut;
                    else if (numWeightIn < numWeightOut)
                        numWeight = numWeightOut - numWeightIn;
                    tbWeightTotal.Text = numWeight.ToString("#,##0.00");

                }
                catch (Exception) {
                }
            }

        }

        private Boolean checkDuplicateRunningNumber() {
            Boolean isDuplicate = false;
            string todayYear = DateTime.Now.ToString("yyyy");
            string startDate = todayYear + "-01-01";
            string endDate = todayYear + "-12-31";

            //sql get weight id
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT เลขที่เอกสาร FROM weight WHERE เลขที่เอกสาร = '" + tbDocNum.Text + "' AND วันที่ BETWEEN '" + startDate + "' AND '" + endDate + "' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                     isDuplicate = true;
                    //MessageBox.Show("บันทึกเรียบร้อย", "บันทึก", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
            }
            dl.close();
            return isDuplicate;
        }

        private Boolean checkDuplicateCarLicense()
        {
            Boolean isDuplicate = false;
            string today = DateTime.Now.ToString("yyyy-MM-dd");

            //sql get weight id
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT ทะเบียนรถ FROM weight WHERE ทะเบียนรถ = '" + tbCarLicense.Text + "' AND วันที่ = '" + today + "' AND น้ำหนักรวม = '0.00' AND NOT รหัสลูกค้า = '99' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    isDuplicate = true;
                    //MessageBox.Show("บันทึกเรียบร้อย", "บันทึก", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
            }
            dl.close();
            return isDuplicate;
        }


        private void btSave_Click(object sender, EventArgs e)
        {
              autoSave();
        }

        private bool checkHistoricalDateConstraint()
        {
            if (Globals.isPermissionEditWeight())
            {
                return true;
            }

            if ((DateTime.Today - dtDate.Value.Date).TotalDays > 1)
            {
                // รายการค้างชั่ง (ชั่งเข้าแล้ว มีแค่น้ำหนักรถ ยังไม่ได้ชั่งออก) ให้บันทึกต่อได้ แม้วันที่จะย้อนหลัง
                if (isPendingWeighOut(tbId.Text))
                    return true;

                MessageBox.Show("ไม่สามารถบันทึกข้อมูลย้อนหลังได้", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // เช็คจากค่าที่บันทึกไว้ใน DB (ไม่ใช่ค่าบนฟอร์ม เพราะตอนชั่งออกช่องน้ำหนักรวมจะมีค่าแล้ว)
        // true = รายการนี้มีอยู่แล้ว มีน้ำหนักรถ แต่น้ำหนักรวมยังเป็น 0
        private bool isPendingWeighOut(string weightId)
        {
            if (string.IsNullOrEmpty(weightId))
                return false;

            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText =
                "SELECT COUNT(*) FROM weight WHERE weight_id = ? " +
                "AND COALESCE(น้ำหนักรถ, 0) <> 0 AND COALESCE(น้ำหนักรวม, 0) = 0";
            pgCommand.Parameters.AddWithValue("", weightId);
            try
            {
                dl.connect();
                object result = pgCommand.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                dl.close();
            }
        }

        private void autoSave()
        {
            if (!checkHistoricalDateConstraint())
                return;

            Boolean isPasswordCorrect = true;
            if (tbCarLicenseId.Text == "" || tbCarLicense.Text == "") {
                MessageBox.Show("ทะเบียนรถเป็นค่าว่าง กรุณาเลือกหน้าต่างชั่งน้ำหนักเข้า หรือใส่เลขทะเบียนรถ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (tbId.Text == "")
            {
                isPasswordCorrect = checkCancelAction();

                //เช็คค่าว่าง
                if (tbDocNum.Text == "")
                    MessageBox.Show("เลขที่การชั่งเป็นค่าว่าง กรุณใส่เลขที่การชั่ง", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //เช็คเลขซ้ำกัน
                else if (checkDuplicateRunningNumber())
                    MessageBox.Show("เลขที่การชั่งนี้ใช้ไปแล้ว กรุณาเข้าหน้าต่างใหม่", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //เช็คเลขทะเบียนซ้ำกัน
                else if (checkDuplicateCarLicense())
                    MessageBox.Show("ทะเบียนรถนี้ยังไม่มีการชั่งออก กรุณาทำการชั่งใหม่", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else if (checkWeightInZero())
                    MessageBox.Show("น้ำหนักชั่งเข้าเป็น 0.00 ไม่สามารถบันทึกข้อมูลได้", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    saveAction();
            }
            else
            {
                isPasswordCorrect = checkCancelAction();
                if (isPasswordCorrect)
                    updateAction();
                else
                    MessageBox.Show("รหัสยกเลิกผิด ไม่สามารถบันทึกข้อมูลได้", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Boolean checkWeightInZero()
        {
            string str = tbWeightIn.Text;
            Double temp;
            Boolean isOk = Double.TryParse(str, out temp);
            Int32 value = isOk ? (Int32)temp : 0;

            return value == 0 ? true : false;
        }

        private void saveAction() {
            Boolean isSuccess = false;
            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "INSERT INTO weight (วันที่, เลขที่เอกสาร, ทะเบียนรถ, จังหวัด, คนขับ, ลูกค้า, น้ำหนักรถ, น้ำหนักรวม, น้ำหนักสินค้า , เลขที่ใบตัก, โรงโม่, ชนิดหิน, จ่ายเงิน, รหัสผู้ชั่ง, รหัสผู้ตัก, ราคาตัน, จำนวณเงิน, ค่าขนส่ง, วันที่ชั่งเข้า, เวลาชั่งเข้า, วันที่ชั่งออก, เวลาชั่งออก, รหัสลูกค้า, ชื่อผู้ชั่ง, ชื่อผู้ตัก, vat, รหัสผู้อนุมัติจ่าย, ชื่อผู้อนุมัติจ่าย, คิว, จำนวนเงินสุทธิ, ประเภทหิน, หน้างาน, ทีม, ล้าง, ขนส่ง, รหัสคนขับ, รหัสทะเบียนรถ, base_weight_station_name,bws, stone_type_id, mill_id, หมายเหตุ, site_id)" +
                                     "VALUES ('" + dtDate.Value.ToString("yyyy-MM-dd") + "','" + tbDocNum.Text + "','" + tbCarLicense.Text + "','" + tbCarCity.Text + "','" + tbDriverName.Text + "','" + tbCustomerName.Text + "','" + kgToTon(tbWeightIn) + "'" + ",'"
                                     + kgToTon(tbWeightOut) + "','" + kgToTon(tbWeightTotal) + "','" + tbRefNum.Text + "','" + tbMillName.Text + "','" + tbStoneTypeName.Text + "','" + getPayRadioValue() + "','" + tbScaleId.Text + "','"
                                     + tbScoopId.Text + "','" + numberFormat(tbPricePerTon.Text,1) + "','" + numberFormat(tbAmount.Text,1) + "','" + tbShipCost.Text + "','" + dtWeightInDate.Value.ToString("yyyy-MM-dd") + "','" + dtWeightInTime.Text + "','" + dtWeightOutDate.Value.ToString("yyyy-MM-dd") + "','" + dtWeightOutTime.Text + "','"
                                     + tbCustomerId.Text + "','" + tbScaleName.Text + "','" + tbScoopName.Text + "','" + numberFormat(tbVat.Text,1) + "','" + tbApproveId.Text + "','" + tbApproveName.Text + "','" + numberFormat(tbQ.Text,1) + "','" + numberFormat(tbAmountVat.Text,1) + "','"
                                     + cbbStoneColor.Text + "','" + tbSiteName.Text + "','" + tbCarTeam.Text + "','" + getCleanRadioValue() + "','" + cbbTransport.Text + "','" + tbDriverId.Text + "','" + tbCarLicenseId.Text + "', (SELECT base_weight_station_name FROM base_weight_station WHERE base_weight_station_id = 1 ) , (SELECT code FROM base_weight_station WHERE base_weight_station_id = 1 ) ,'"
                                     + tbStoneTypeId.Text + "','" + tbMillId.Text + "','" + tbNote.Text + "','" + tbSiteId.Text + "' )";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                isSuccess = runningDocNumberAfterSave();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            dl.close();

            //set WeightId
            if (isSuccess)
                setWeightId();

            //ปิดช่องหลัง save
            disableAfterSave();
        }

        private void saveWeightHistory()
        {

            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "INSERT INTO weight_log (วันที่, เลขที่เอกสาร, ทะเบียนรถ, จังหวัด, คนขับ, ลูกค้า, น้ำหนักรถ, น้ำหนักรวม, น้ำหนักสินค้า , เลขที่ใบตัก, โรงโม่, ชนิดหิน, จ่ายเงิน, รหัสผู้ชั่ง, รหัสผู้ตัก, ราคาตัน, จำนวณเงิน, ค่าขนส่ง, วันที่ชั่งเข้า, เวลาชั่งเข้า, วันที่ชั่งออก, เวลาชั่งออก, รหัสลูกค้า, ชื่อผู้ชั่ง, ชื่อผู้ตัก, vat, รหัสผู้อนุมัติจ่าย, ชื่อผู้อนุมัติจ่าย, คิว, จำนวนเงินสุทธิ, ประเภทหิน, หน้างาน, ทีม, ล้าง, ขนส่ง, รหัสคนขับ, รหัสทะเบียนรถ, base_weight_station_name, stone_type_id, mill_id, หมายเหตุ, site_id)" +
                                     "VALUES ('" + dtDate.Value.ToString("yyyy-MM-dd") + "','" + tbDocNum.Text + "','" + tbCarLicense.Text + "','" + tbCarCity.Text + "','" + tbDriverName.Text + "','" + tbCustomerName.Text + "','" + kgToTon(tbWeightIn) + "'" + ",'"
                                     + kgToTon(tbWeightOut) + "','" + kgToTon(tbWeightTotal) + "','" + tbRefNum.Text + "','" + tbMillName.Text + "','" + tbStoneTypeName.Text + "','" + getPayRadioValue() + "','" + tbScaleId.Text + "','"
                                     + tbScoopId.Text + "','" + numberFormat(tbPricePerTon.Text, 1) + "','" + numberFormat(tbAmount.Text, 1) + "','" + tbShipCost.Text + "','" + dtWeightInDate.Value.ToString("yyyy-MM-dd") + "','" + dtWeightInTime.Text + "','" + dtWeightOutDate.Value.ToString("yyyy-MM-dd") + "','" + dtWeightOutTime.Text + "','"
                                     + tbCustomerId.Text + "','" + tbScaleName.Text + "','" + tbScoopName.Text + "','" + numberFormat(tbVat.Text, 1) + "','" + tbApproveId.Text + "','" + tbApproveName.Text + "','" + numberFormat(tbQ.Text, 1) + "','" + numberFormat(tbAmountVat.Text, 1) + "','"
                                     + cbbStoneColor.Text + "','" + tbSiteName.Text + "','" + tbCarTeam.Text + "','" + getCleanRadioValue() + "','" + cbbTransport.Text + "','" + tbDriverId.Text + "','" + tbCarLicenseId.Text + "', (SELECT base_weight_station_name FROM base_weight_station WHERE base_weight_station_id = 1 ) ,'"
                                     + tbStoneTypeId.Text + "','" + tbMillId.Text + "','" + tbNote.Text + "','" + tbSiteId.Text + "' )";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            dl.close();

        }

        private void setWeightId() {
            //sql get weight id
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT weight_id FROM public.weight WHERE เลขที่เอกสาร = '" + tbDocNum.Text + "' AND วันที่ = '" + dtDate.Value.ToString("yyyy-MM-dd") + "' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string rdStr = reader["weight_id"].ToString();
                    tbId.Text = rdStr;
                    //MessageBox.Show("บันทึกเรียบร้อย", "บันทึก", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception)
            {
            }
            dl.close();
        }

        private void updateAction()
        {
            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "UPDATE weight SET ทะเบียนรถ = '" + tbCarLicense.Text + "' , จังหวัด = '" + tbCarCity.Text + "' , คนขับ = '" + tbDriverName.Text + "', ลูกค้า = '" + tbCustomerName.Text + "' , น้ำหนักรถ = '" + kgToTon(tbWeightIn) + "' , น้ำหนักรวม = '" + kgToTon(tbWeightOut) + "'" +
                                    " , น้ำหนักสินค้า = '" + kgToTon(tbWeightTotal) + "' , เลขที่ใบตัก = '" + tbRefNum.Text + "' , โรงโม่ = '" + tbMillName.Text + "' , ชนิดหิน = '" + tbStoneTypeName.Text + "' , จ่ายเงิน = '" + getPayRadioValue() + "' , รหัสผู้ชั่ง = '" + tbScaleId.Text + "'" +
                                    " , รหัสผู้ตัก = '" + tbScoopId.Text + "' , ราคาตัน = '" + numberFormat(tbPricePerTon.Text, 1) + "' , จำนวณเงิน = '" + numberFormat(tbAmount.Text, 1) + "' , ค่าขนส่ง = '" + tbShipCost.Text + "' , วันที่ชั่งเข้า = '" + dtWeightInDate.Value.ToString("yyyy-MM-dd") + "' , เวลาชั่งเข้า = '" + dtWeightInTime.Text + "'" +
                                    " , วันที่ชั่งออก = '" + dtWeightOutDate.Value.ToString("yyyy-MM-dd") + "' , เวลาชั่งออก = '" + dtWeightOutTime.Text + "'  , รหัสลูกค้า = '" + tbCustomerId.Text + "'  , ชื่อผู้ชั่ง = '" + tbScaleName.Text + "' , ชื่อผู้ตัก = '" + tbScoopName.Text + "' , vat = '" + numberFormat(tbVat.Text, 1) +
                                    "' , รหัสผู้อนุมัติจ่าย = '" + tbApproveId.Text + "' , ชื่อผู้อนุมัติจ่าย = '" + tbApproveName.Text + "' , คิว = '" + numberFormat(tbQ.Text, 1) + "' , ชนิดvat = '" + getVatRadioValue() + "' , จำนวนเงินสุทธิ = '" + numberFormat(tbAmountVat.Text, 1) + "' , ประเภทหิน = '" + cbbStoneColor.Text +
                                    "' , site_id = '" + tbSiteId.Text + "' , stone_type_id = '" + tbStoneTypeId.Text + "' , mill_id = '" + tbMillId.Text + "' , หมายเหตุ = '" + tbNote.Text +
                                    "' , หน้างาน = '" + tbSiteName.Text + "' , ทีม = '" + tbCarTeam.Text + "' , ล้าง = '" + getCleanRadioValue() + "' , ขนส่ง = '" + cbbTransport.Text + "' , รหัสคนขับ = '" + tbDriverId.Text + "' , รหัสทะเบียนรถ = '" + tbCarLicenseId.Text + "' WHERE วันที่ = '" + dtDate.Value.ToString("yyyy-MM-dd") + "' AND weight_id = " + tbId.Text + " ; ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                //MessageBox.Show("บันทึกเรียบร้อย", "บันทึก", MessageBoxButtons.OK, MessageBoxIcon.Information);
                while (reader.Read())
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            dl.close();

            //ปิดช่องหลัง save
            disableAfterSave();
        }

        private void disableAfterSave()
        {
            if (!Globals.isPermissionEditWeight())
            {
                if (!checkZeroStr(tbWeightIn.Text))
                    disableBtAfterRead(1);
                if (!checkZeroStr(tbWeightOut.Text))
                    disableBtAfterRead(2);
            }


            //รหัสยกเลิกให้ปิดช่องให้หมด
            disableCancelId();

            //19-09-2023 มาเก็บ weight history ตรงนี้นะ
            saveWeightHistory();
        }

        private void disableCancelId()
        {
            if (tbCustomerId.Text == "99RM" || tbCustomerId.Text == "99")
            {
                disableBtAfterRead(4);
                if (checkEmptyTB(tbNote))
                {
                    MessageBox.Show("กรุณาใส่เหตุผลในการยกเลิก", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbNote.Select();
                }
                updateStatusCancel(true);
            }
            else {
                updateStatusCancel(false);
            }
        }

        private void updateStatusCancel(Boolean status)
        {
            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "UPDATE weight SET is_cancel =  "+ status  + "  WHERE วันที่ = '" + dtDate.Value.ToString("yyyy-MM-dd") + "' AND weight_id = " + tbId.Text + " ; ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                //MessageBox.Show("บันทึกเรียบร้อย", "บันทึก", MessageBoxButtons.OK, MessageBoxIcon.Information);
                while (reader.Read())
                {

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            dl.close();
        }

        private Boolean checkZeroStr(string str)
        {
            Double temp;
            Boolean isOk = Double.TryParse(str, out temp);
            Int32 value = isOk ? (Int32)temp : 0;

            return value == 0 ? true : false;
        }

        //get combobox id use to save or update
        private string getComboboxId(ComboBox cbb)
        {
            string tmp = "";

            if (cbb.SelectedIndex > -1)
            {
                ComboboxValue tmpComboboxValue = (ComboboxValue)cbb.SelectedItem;
                tmp = tmpComboboxValue.Id;
            }
            return tmp;
        }

        private string getMillId() {
            string mill_id = "";
            if (rbMillNo.Checked)
                mill_id = "00";
            else if (rbMill1.Checked)
                mill_id = "01";
            else if (rbMill2.Checked)
                mill_id = "02";
            else if (rbMill3.Checked)
                mill_id = "03";
            return mill_id;
        }

        private string getComboboxSiteUpdate()
        {

            string selectedName = cbbSite.Text;
            string selectedId = "";

            foreach (ComboboxValue item in cbbSite.Items)
            {

                if (item.Name == selectedName)
                {
                    selectedId = item.Id;
                    break;
                }
            }
            return selectedId;
        }

        private string getComboboxStoneTypeUpdate()
        {

            string selectedName = cbbStoneType.Text;
            string selectedId = "";

            foreach (ComboboxValue item in cbbStoneType.Items)
            {

                if (item.Name == selectedName)
                {
                    selectedId = item.Id;
                    break;
                }
            }
            return selectedId;
        }

        private string getComboboxMillUpdate()
        {

            string selectedName = cbbMill.Text;
            string selectedId = "";

            foreach (ComboboxValue item in cbbMill.Items)
            {

                if (item.Name == selectedName)
                {
                    selectedId = item.Id;
                    break;
                }
            }
            return selectedId;
        }

        private Boolean runningDocNumberAfterSave()
        {
            Boolean isSuccess = false;
            string todayYear = DateTime.Now.ToString("yyyy");
            //sql find
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public.seq_doc_num where run_year = '"+ todayYear + "'";
            try
            {

                //sql update
                pgCommand.CommandText = "UPDATE public.seq_doc_num SET run_number = '" + tbDocNum.Text + "' where run_year = '" + todayYear + "'";
                OdbcDataReader reader = pgCommand.ExecuteReader();
                isSuccess = true;

            }
            catch (Exception)
            {
            }
            return isSuccess;
        }

        private string getMillRadioValue() {
            string value = "";
            if (rbMill1.Checked)
                value = rbMill1.Text;
            else if (rbMill2.Checked)
                value = rbMill2.Text;
            else if (rbMill3.Checked)
                value = rbMill3.Text;
            else if (rbMillNo.Checked)
                value = rbMillNo.Text;
            return value;
        }

        private string getCleanRadioValue()
        {
            string value = "";
            if (rbCleanStone.Checked)
                value = rbCleanStone.Text;
            else if (rbCleanWater.Checked)
                value = rbCleanWater.Text;
            else if (rbCleanNo.Checked)
                value = rbCleanNo.Text;
            return value;
        }
        private string getPayRadioValue()
        {
            string value = "";
            if (rbCash.Checked)
                value = rbCash.Text;
            else if (rbCredit.Checked)
                value = rbCredit.Text;
            if (rbTrans.Checked)
                value = rbTrans.Text;
            return value;
        }

        private string getVatRadioValue()
        {
            string value = null;
            if (rbbNonVat.Checked)
                value = rbbNonVat.Text;
            else if (rbbVat.Checked)
                value = rbbVat.Text;
            return value;
        }

        private string getVatRadioValuePrint()
        {
            string value = null;
            if (rbbNonVat.Checked)
            {
                value = "ใบส่งของ";
                Company.CompanyName = " ";
                Company.Address = " ";
                Company.Email = " ";
                Company.Telephone = " ";
                Company.TTelephone = " ";
                Company.TEmail = " ";
            }
            else if (rbbVat.Checked)
            {
                value = "ใบส่งสินค้า";
                getDefaultCompany();
            }
            else
            {
                value = "";
            }
            return value;
        }



        private void getDefaultCompany()
        {
            //sql find company
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public.base_company where base_company_id = 1 ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    Company.CompanyName = reader["company_name"].ToString();
                    Company.Address = reader["address"].ToString();
                    Company.Telephone = reader["telephone"].ToString();
                    Company.Email = reader["email"].ToString();
                }
            }
            catch (Exception)
            {
            }
            dl.close();

        }


        /* autoComplete Setting */
        private void autoCompleteSetting(TextBox tb, string field, string tableName)
        {
            tb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            tb.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public." + tableName;
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string rdStr = reader[field].ToString();
                    coll.Add(rdStr);
                }
            }
            catch (Exception) {
            }
            tb.AutoCompleteCustomSource = coll;
            dl.close();
        }

        /* autoComplete Setting By Company*/
        private void autoCompleteSettingByCompany(TextBox tb, string field, string tableName)
        {
            tb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            tb.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public." + tableName + " where company = '"+ Company.Code + "' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string rdStr = reader[field].ToString();
                    coll.Add(rdStr);
                }
            }
            catch (Exception)
            {
            }
            tb.AutoCompleteCustomSource = coll;
            dl.close();
        }

        /* autoComplete Setting By Weight Type*/
        private void autoCompleteSettingByWeightType(TextBox tb, string field, string tableName)
        {
            tb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            tb.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public." + tableName + " where weight_type = 2 or  weight_type = 3 ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string rdStr = reader[field].ToString();
                    coll.Add(rdStr);
                }
            }
            catch (Exception)
            {
            }
            tb.AutoCompleteCustomSource = coll;
            dl.close();
        }

        /* autoComplete Setting */
        private void autoCompleteSettingInactive(TextBox tb, string field, string tableName)
        {
            tb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            tb.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection coll = new AutoCompleteStringCollection();

            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public." + tableName + " where inactive = false ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string rdStr = reader[field].ToString();
                    coll.Add(rdStr);

                }
            }
            catch (Exception)
            {
            }
            tb.AutoCompleteCustomSource = coll;
            dl.close();
        }

        /* Fills two autocomplete textboxes (id + name) from a single query/connection instead of two,
         * since the previous code ran the same "SELECT * FROM table [where]" twice just to split out one column each time. */
        private void autoCompleteSettingPair(TextBox tbId, string fieldId, TextBox tbName, string fieldName, string tableName, string whereClause, Action<List<ComboboxValue>> onRow)
        {
            tbId.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            tbId.AutoCompleteSource = AutoCompleteSource.CustomSource;
            tbName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            tbName.AutoCompleteSource = AutoCompleteSource.CustomSource;

            AutoCompleteStringCollection collId = new AutoCompleteStringCollection();
            AutoCompleteStringCollection collName = new AutoCompleteStringCollection();
            List<ComboboxValue> rowCache = onRow != null ? new List<ComboboxValue>() : null;

            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT * FROM public." + tableName + (string.IsNullOrEmpty(whereClause) ? "" : " " + whereClause);
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string idVal = reader[fieldId].ToString();
                    string nameVal = reader[fieldName].ToString();
                    collId.Add(idVal);
                    collName.Add(nameVal);
                    rowCache?.Add(new ComboboxValue(idVal, nameVal));
                }
            }
            catch (Exception)
            {
            }
            tbId.AutoCompleteCustomSource = collId;
            tbName.AutoCompleteCustomSource = collName;
            dl.close();

            if (rowCache != null)
                onRow(rowCache);
        }

        // overload without row-capture callback, used where the combo cache isn't needed
        private void autoCompleteSettingPair(TextBox tbId, string fieldId, TextBox tbName, string fieldName, string tableName, string whereClause)
        {
            autoCompleteSettingPair(tbId, fieldId, tbName, fieldName, tableName, whereClause, null);
        }

        private void tbCustomerName_TextChanged(object sender, EventArgs e)
        {
            //customerNameTextChanged();
        }

        private void customerNameTextChanged()
        {
            if (tbCustomerName != null && tbCustomerName.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_customer where ชื่อลูกค้า = '" + tbCustomerName.Text + "' and weight_type = 2 or weight_type = 3";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["รหัสลูกค้า"].ToString();
                        tbCustomerId.Text = rdStr;
                    }

                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        MessageBox.Show("ไม่มีชื่อลูกค้า " + tbCustomerName.Text, "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tbCustomerId.Text = "";
                        tbCustomerName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
                Weight.CustomerAddress = getPrintFromDB("base_customer", "ที่อยู่", "รหัสลูกค้า", tbCustomerId.Text);
            }
            else
            {
                tbCustomerId.Text = "";
                Weight.CustomerAddress = " ";
            }
        }

        private void tbCustomerId_TextChanged(object sender, EventArgs e)
        {
            //customerIdTextChanged();
        }

        private void customerIdTextChanged()
        {
            if (tbCustomerId != null && tbCustomerId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_customer where รหัสลูกค้า = '" + tbCustomerId.Text + "' and weight_type = 2 or  weight_type = 3";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อลูกค้า"].ToString();
                        tbCustomerName.Text = rdStr;
                    }

                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        MessageBox.Show("ไม่มีรหัสลูกค้า " + tbCustomerId.Text, "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tbCustomerId.Text = "";
                        tbCustomerName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
                Weight.CustomerAddress = getPrintFromDB("base_customer", "ที่อยู่", "รหัสลูกค้า", tbCustomerId.Text);
            }
            else
            {
                tbCustomerName.Text = "";
                Weight.CustomerAddress = " ";
            }
        }



        private void tbScoopId_TextChanged(object sender, EventArgs e)
        {

        }
        private void tbScoopName_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbScaleId_TextChanged(object sender, EventArgs e)
        {
            if (tbScaleId != null && tbScaleId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.users where username = '" + tbScaleId.Text + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["firstname"].ToString();
                        tbScaleName.Text = rdStr;
                    }
                }
                catch (Exception) {
                }
                dl.close();
            }
            else {
                tbScaleName.Text = "";
            }
        }

        private void tbScaleName_TextChanged(object sender, EventArgs e)
        {
            if (tbScaleName != null && tbScaleName.Text != "") {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.users where firstname = '" + tbScaleName.Text + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["username"].ToString();
                        tbScaleId.Text = rdStr;
                    }
                }
                catch (Exception) {
                }
                dl.close();
            }
            else {
                tbScaleId.Text = "";
            }

        }

        private void tbPricePerTon_TextChanged(object sender, EventArgs e)
        {
            calculateAmount();
            calculateVat();
        }
        private void tbWeightTotal_TextChanged(object sender, EventArgs e)
        {
            calculateAmount();
            calculateVat();
            calculatenumQ();
        }

        private void calculateAmount() {
            try {
                double total = 0;
                total = Convert.ToDouble(tbWeightTotal.Text);
                double price = 0;
                price = Convert.ToDouble(tbPricePerTon.Text);
                double amount = 0;
                amount = (total / 1000) * price;
                tbAmountVat.Text = amount.ToString("#,##0.00");

                //set Temp
                tbAmount.Text = tbAmountVat.Text;
            }
            catch (Exception ex) {
                //MessageBox.Show(ex.ToString());
            }
        }

        private void calculatenumQ() {
            try
            {
                if (!checkZeroStr(tbWeightIn.Text) && !checkZeroStr(tbWeightOut.Text) && tbStoneTypeName != null && tbStoneTypeName.Text != "")
                {
                    double numCalQ = Convert.ToDouble(strCalQ);
                    double numWeightTotal = Convert.ToDouble(tbWeightTotal.Text);
                    double numQ = numWeightTotal / (numCalQ * 1000);
                    tbQ.Text = numQ.ToString("#,##0.00");
                }
                else
                {
                    tbQ.Text = "0.00";
                }

            }
            catch (Exception e)
            {

            }
        }

        private void btPrintIn_Click(object sender, EventArgs e)
        {
            if (!checkHistoricalDateConstraint())
                return;

            //เช็คค่าว่าง
            showErrorWeightInEmty();

            //ปริ้น
            preparePrint(1);

            if (checkDuplicateRunningNumber() && tbId.Text == ""){
                //ไม่ต้องทำไร
            }
            else{
                FPrint f = new FPrint();
                f.ShowDialog();
            }
            //save อัตโนมัติ
            autoSave();
        }

        private void preparePrint(int mode) {
            Company.TTelephone = "โทร";
            Company.TEmail = "E-mail";
            Weight.Date = dtDate.Text;
            Weight.DocNum = tbDocNum.Text;
            Weight.Mill = strNotEmty(tbMillName.Text);
            Weight.DriverName = strNotEmty(tbDriverName.Text);
            Weight.CustomerName = strNotEmty(tbCustomerName.Text);
            Weight.CustomerAddress = getPrintFromDB("base_customer", "ที่อยู่", "รหัสลูกค้า", tbCustomerId.Text);
            Weight.StoneType = strNotEmty(tbStoneTypeName.Text);
            Weight.CarLicense = strNotEmty(tbCarLicense.Text);
            Weight.CarCity = strNotEmty(tbCarCity.Text);
            Weight.DateIn = strNotEmty(dtWeightInDate.Text);
            Weight.TimeIn = strNotEmty(dtWeightInTime.Text);
            Weight.DateOut = strNotEmty(dtWeightOutDate.Text);
            Weight.TimeOut = strNotEmty(dtWeightOutTime.Text);
            Weight.WeightIn = kgToTon(tbWeightIn);
            Weight.WeightOut = kgToTon(tbWeightOut);
            Weight.WeightTotal = kgToTon(tbWeightTotal);
            Weight.Price = tbPricePerTon.Text;
            Weight.Amount = tbAmount.Text;
            Weight.Vat = tbVat.Text;
            Weight.AmountVat = tbAmountVat.Text;
            Weight.Q = tbQ.Text;
            Weight.Team = strNotEmty(tbCarTeam.Text);
            Weight.StoneColor = strNotEmty(cbbStoneColor.Text);
            Weight.Site = strNotEmty(tbSiteName.Text);
            Weight.ApproveName = strNotEmty(tbApproveName.Text);
            Weight.Pay = strNotEmty(getPayRadioValue());
            Weight.VatType = strNotEmty(getVatRadioValuePrint());
            Weight.Clean = strNotEmty(getCleanRadioValue());
            Weight.Transport = strNotEmty(cbbTransport.Text);
            Weight.ScoopName = strNotEmty(tbScoopName.Text);
            Weight.Note = strNotEmty(tbNote.Text);

            HandleSuccessfulPrint();

            if (mode.Equals(3))
            {
                //ปริ้นทั้ง IN และ OUT
                Company.TDocName = "เลขที่การชั่ง";
            }
            else if (mode.Equals(2)) {
                //ปริ้น OUT
                Weight.Pay = " ";
                Weight.DocNum = " ";
                Weight.DateIn = " ";
                Weight.TimeIn = " ";
                Weight.WeightIn = " ";
                Weight.CustomerName = " ";
                Weight.CustomerAddress = " ";
                Weight.Site = " ";
                Weight.StoneType = " ";
                Weight.CarLicense = " ";
                Weight.CarCity = " ";
                Weight.DriverName = " ";
                Weight.Team = " ";
                Company.TDocName = " ";
            }
            else if (mode.Equals(1)) {
                //ปริ้น IN
                Weight.Mill = " ";
                Weight.StoneColor = " ";
                Weight.Clean = " ";                
                Weight.ApproveName = " ";
                Weight.DateOut = " ";
                Weight.TimeOut = " ";
                Weight.WeightOut = " ";
                Weight.WeightTotal = " ";
                Weight.Q = " ";
                Weight.Pay = " ";
                Weight.Price = " ";
                Weight.Amount = " ";
                Weight.Vat = " ";
                Weight.AmountVat = " ";
                Weight.Transport = " ";
                Company.TDocName = "เลขที่การชั่ง";
            }

        }

        private int findLastCopyByWeightId()
        {
            int copy_num = 0;

            if (tbId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "select copy_num from weight_copy where weight_id = '" + tbId.Text + "' ORDER BY weight_copy_id DESC LIMIT 1";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    if (reader.Read())
                    {
                        copy_num = Convert.ToInt32(reader["copy_num"].ToString());
                    }
                    else
                    {
                        copy_num = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                dl.close();
            }

            return copy_num;
        }


        private void HandleSuccessfulPrint()
        {
            int copy_num = findLastCopyByWeightId();
            copy_num++;

            Weight.DatePrint = DateTime.Now.ToString("yyyy-MM-dd");
            Weight.DatePrintAndCopyNum = DateTime.Now.ToString("dd/MM") + "#" + copy_num;
            Weight.TimePrint = DateTime.Now.ToString("HH:mm:ss");

            //save weight copy
            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "INSERT INTO weight_copy (copy_num, date_print, time_print, user_print, weight_id )" +
                                     "VALUES ('" + copy_num + "','" + Weight.DatePrint + "','" + Weight.TimePrint + "','" + Globals.UserId + "','" + tbId.Text + "' )";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
            dl.close();
        }

        private string strNotEmty(string str) {
            return str == "" ? " " : str;
        }

        private string zeroNotEmty(string str)
        {
            return str == "0.00" || str == "0.000" ? " " : str;
        }

        private string getPrintFromDB(string database, string field, string fieldCondition, string condition) {
            //sql
            string rdStr = " ";
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT "+ field + " FROM public."+ database + " where "+fieldCondition+" = '" + condition + "' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    rdStr = reader[field].ToString();
                }
            }
            catch (Exception)
            {
            }
            dl.close();


            if (rdStr == null || rdStr == ""){
                rdStr = " ";
            }

            return rdStr;

        }

        private string kgToTon(TextBox tb)
        {
            double tmp = Convert.ToDouble(tb.Text);
            double deci = tmp/1000;
            string str = string.Format("{0:0.000}", deci);
            return str;
        }

        private void btLoadCustomer_Click(object sender, EventArgs e)
        {
            TableCustomer tc = new TableCustomer(this);
            tc.ShowDialog();
        }

        private void cbbStoneType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT ค่าคำนวณคิว FROM public.base_stone_type where ชื่อหิน = '" + cbbStoneType.Text + "' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string rdStr = reader["ค่าคำนวณคิว"].ToString();
                    strCalQ = rdStr;
                }
            }
            catch (Exception)
            {
            }
            dl.close();

            //Weight.StoneColor = getPrintFromDB("base_stone_type", "ประเภทหิน", "ชื่อหิน", cbbStoneType.Text);
            //คำนวณค่าคิว
            calculatenumQ();
        }
        private void textboxFormatDecimal(object sender, KeyPressEventArgs e, TextBox textBox)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }

            if (!char.IsControl(e.KeyChar))
            {

                textBox = (TextBox)sender;

                if (textBox.Text.IndexOf('.') > -1 &&
                         textBox.Text.Substring(textBox.Text.IndexOf('.')).Length >= 3)
                {
                    e.Handled = true;
                }

            }

        }

        private void tbPricePerTon_Leave(object sender, EventArgs e)
        {
            convertFormatToDecimal(tbPricePerTon);
        }

        private void rbbNonVat_CheckedChanged(object sender, EventArgs e)
        {
            if (rbbNonVat.Checked)
                tbAmountVat.Text = tbAmount.Text;
        }

        private void rbbVat_CheckedChanged(object sender, EventArgs e)
        {
            if (rbbVat.Checked)
            {
                try
                {
                    double tempAmount = Convert.ToDouble(tbAmount.Text);
                    double vat = (tempAmount * 7.0) / 100;
                    tbVat.Text = vat.ToString("#,##0.00");
                    double total = tempAmount + vat;
                    tbAmountVat.Text = total.ToString("#,##0.00");
                }
                catch (Exception ec)
                {

                }
            }
            else {
                tbVat.Text = "0.00";
            }
        }

        private void calculateVat() {
            if (rbbVat.Checked)
            {
                try
                {
                    double tempAmount = Convert.ToDouble(tbAmount.Text);
                    double vat = (tempAmount * 7.0) / 100;
                    tbVat.Text = vat.ToString("#,##0.00");
                    double total = tempAmount + vat;
                    tbAmountVat.Text = total.ToString("#,##0.00");
                }
                catch (Exception ec)
                {
                }
            }else if (rbbNonVat.Checked)
            {
                tbAmountVat.Text = tbAmount.Text;
                tbVat.Text = "0.00";
            }
        }

        private void tbApproveId_TextChanged(object sender, EventArgs e)
        {
            if (tbApproveId != null && tbApproveId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_approve where รหัสผู้อนุมัติจ่าย = '" + tbApproveId.Text + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อผู้อนุมัติจ่าย"].ToString();
                        tbApproveName.Text = rdStr;
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbApproveName.Text = "";
            }

        }

        private void tbApproveName_TextChanged(object sender, EventArgs e)
        {
            if (tbApproveName != null && tbApproveName.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_approve where ชื่อผู้อนุมัติจ่าย = '" + tbApproveName.Text + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["รหัสผู้อนุมัติจ่าย"].ToString();
                        tbApproveId.Text = rdStr;
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbApproveId.Text = "";
            }
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }
        private void convertFormatToDecimal(TextBox tb) {
            try
            {
                double d = Convert.ToDouble(tb.Text);
                tb.Text = d.ToString("#,##0.00");
            }
            catch (Exception ex) {
                MessageBox.Show("ชนิดของข้อมูลผิด กรุณากรอกข้อมูลใหม่", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb.Text = "0.00";
            }
        }

        private void tbWeightTotal_Leave(object sender, EventArgs e)
        {
            convertFormatToDecimal(tbWeightTotal);
        }

        private void tbAmount_Leave(object sender, EventArgs e)
        {
            convertFormatToDecimal(tbAmount);
        }
        
        private void tbVat_Leave(object sender, EventArgs e)
        {
            convertFormatToDecimal(tbVat);
        }

        private void tbAmountVat_Leave(object sender, EventArgs e)
        {
            convertFormatToDecimal(tbAmountVat);
        }

        private void tbQ_Leave(object sender, EventArgs e)
        {
            convertFormatToDecimal(tbQ);
        }

        private void tbWeightOut_TextChanged(object sender, EventArgs e)
        {
            calculateWeight();
        }

        private void tbWeightIn_TextChanged(object sender, EventArgs e)
        {
            calculateWeight();
        }

        private void tbCarLicense_TextChanged(object sender, EventArgs e)
        {
            /*ค้นหาทีม ปิดไว้ก่อน
            if (tbCarLicense != null && tbCarLicense.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                //pgCommand.CommandText = "SELECT รหัสทีม FROM public.base_car where ชื่อรถร่วม = '" + tbCarLicense.Text + "' ";
                pgCommand.CommandText = "SELECT base_car_team.ชื่อทีม FROM base_car INNER JOIN base_car_team ON base_car.รหัสทีม = base_car_team.รหัสทีม WHERE base_car.ชื่อรถร่วม = '" + tbCarLicense.Text + "' ";
                try
                {
                    collCarTeam.Clear();
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อทีม"].ToString();
                        tbCarTeam.Text = rdStr;
                        collCarTeam.Add(rdStr);
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbCarTeam.Text = "";
            }
            */
        }


        private void tbCarTeam_Click(object sender, EventArgs e)
        {
            tbCarTeam.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            tbCarTeam.AutoCompleteSource = AutoCompleteSource.CustomSource;
            tbCarTeam.AutoCompleteCustomSource = collCarTeam;  
        }

        // Runs on the UI thread on a fixed interval, draining whatever arrived since the
        // last tick in one go and updating the UI once, instead of once per DataReceived event.
        private void timerWeight_Tick(object sender, EventArgs e)
        {
            string pending;
            lock (_rxLock)
            {
                if (_rxBuffer.Length == 0)
                    return;
                pending = _rxBuffer.ToString();
                _rxBuffer.Clear();
            }

            int maxTextLength = 50; // maximum text length in text box
            if (tbData.TextLength > maxTextLength)
                tbData.Text = tbData.Text.Remove(0, tbData.TextLength - maxTextLength);

            // This application is connected to a GPS sending ASCCI characters, so data is converted to text
            tbData.AppendText(pending);
            tbData.ScrollToCaret();

            // JOB ขาเข้า และ  New ล่างสุด 13-08-2025 และ ผลิต
            string parsedWeight = ParseWeightFromBuffer(tbData.Text, tbWeigtData.Text, CurrentWeightFormat, out bool matchedButUnchanged);
            if (parsedWeight != null)
            {
                tbWeigtData.Text = parsedWeight;
                //tbWeigtData.ForeColor = Color.LightCoral;

                // Adapted from Master_Blue_1: any change in the incoming weight restarts
                // the settle window before the read buttons become usable again.
                _weightIsStable = false;
                RefreshReadButtonsEnabledState();
                _weightStableTimer.Stop();
                _weightStableTimer.Start();
            }
            else if (matchedButUnchanged)
            {
                tbWeigtData.ForeColor = Color.LightGreen;
            }

        }

        // ค่ารูปแบบข้อมูลตาชั่งที่ใช้งานอยู่ตอนนี้ ผูกกับ cboWeightFormat ใน ucHelp
        // ค่าเริ่มต้นคือรูปแบบเดิมของ Stock (ParenCR) เพื่อไม่ให้พฤติกรรมเดิมเปลี่ยนถ้าไม่มีใครไปแตะการตั้งค่านี้
        internal static WeightFormat CurrentWeightFormat = WeightFormat.ParenCR;

        // Extracted from timerWeight_Tick so the exact same parsing rule can be reused
        // by ucHelp's scale-data test panel, without duplicating the regex logic.
        // Returns the new (formatted) weight text if the parsed value differs from
        // previousDisplayedValue, or null if nothing matched / the buffer couldn't be parsed.
        // matchedButUnchanged is true when a value matched but is the same as before.
        //
        // Every Stock site historically hardcoded its own extraction rule in a separate
        // branch; TryParse_* below are those rules (verified against each branch's actual
        // code), selectable here instead of requiring a separate compiled build per site.
        internal static string ParseWeightFromBuffer(string accumulatedText, string previousDisplayedValue, WeightFormat format, out bool matchedButUnchanged)
        {
            matchedButUnchanged = false;
            string value;
            try
            {
                switch (format)
                {
                    case WeightFormat.QMarker: value = TryParse_QMarker(accumulatedText); break;
                    case WeightFormat.JobOutQMarker: value = TryParse_JobOutQMarker(accumulatedText); break;
                    case WeightFormat.PMarker: value = TryParse_PMarker(accumulatedText); break;
                    case WeightFormat.PQDual: value = TryParse_PQDual(accumulatedText); break;
                    case WeightFormat.KNTerminated: value = TryParse_UnitTerminated(accumulatedText, "KN"); break;
                    case WeightFormat.KgTerminated: value = TryParse_UnitTerminated(accumulatedText, "kg"); break;
                    case WeightFormat.NsmCsv: value = TryParse_NsmCsv(accumulatedText); break;
                    case WeightFormat.SrdSigned: value = TryParse_SrdSigned(accumulatedText); break;
                    case WeightFormat.SrdStxSigned: value = TryParse_SrdStxSigned(accumulatedText); break;
                    case WeightFormat.TymFixedWidth: value = TryParse_TymFixedWidth(accumulatedText); break;
                    case WeightFormat.FixedOffsetTail: value = TryParse_FixedOffsetTail(accumulatedText); break;
                    case WeightFormat.PlainPadded: value = TryParse_PlainPadded(accumulatedText); break;
                    case WeightFormat.ParenCR:
                    default: value = TryParse_ParenCR(accumulatedText); break;
                }
            }
            catch (Exception)
            {
                value = null;
            }

            if (value == null)
                return null;

            if (String.Compare(previousDisplayedValue, value) != 0)
                return value;

            matchedButUnchanged = true;
            return null;
        }

        // รูปแบบเดิมของ Stock (ค่าเริ่มต้น): ตัดถึง \r ตัวสุดท้าย เอาเลขหลัง "(" +3 ตัวอักษร
        private static string TryParse_ParenCR(string text)
        {
            string newString = text.Remove(text.LastIndexOf("\r"));
            string remainingText = newString.Substring(newString.LastIndexOf("(") + 3);
            MatchCollection mc = Regex.Matches(remainingText, @"\d+");
            if (mc.Count == 0) return null;
            return mc[0].Value.TrimStart('0').PadLeft(1, '0');
        }

        // ตัดถึง \r ตัวสุดท้าย เอาเลขหลัง "q" ตัวสุดท้าย ตรวจสอบค่าก่อนใช้ (ไม่ตัดเลข 0 นำหน้า)
        private static string TryParse_QMarker(string text)
        {
            string newString = text.Remove(text.LastIndexOf("\r"));
            string remainingText = newString.Substring(newString.LastIndexOf("q"));
            MatchCollection mc = Regex.Matches(remainingText, @"\d+");
            if (mc.Count == 0) return null;
            return ValidateMarkerValue(mc[0].Value);
        }

        // JOB ขาออก (เครื่องแม่): ตัดถึง ETB (0x17) ตัวสุดท้าย เอาเลขหลัง "q" ตัวสุดท้าย
        // ต่างจาก QMarker ตรงที่ค่าหาร 10 ไม่ลงตัวหรือเกิน 100000 จะตัดหลักสุดท้ายทิ้งแล้วใช้ค่านั้น (ไม่ใช่ข้ามไป)
        private static string TryParse_JobOutQMarker(string text)
        {
            string newString = text.Remove(text.LastIndexOf("\x17"));
            string remainingText = newString.Substring(newString.LastIndexOf("q"));
            MatchCollection mc = Regex.Matches(remainingText, @"\d+");
            if (mc.Count == 0) return null;

            string rawValue = mc[0].Value;
            int val = Int32.Parse(rawValue);
            if (val % 10 != 0 || val > 100000)
            {
                string cut = rawValue.Remove(rawValue.Length - 1);
                return cut.Length == 0 ? "0" : cut;
            }
            if (val < 10) return "0";
            return rawValue.TrimStart('0').PadLeft(1, '0');
        }

        // เหมือน ParenCR แต่ตัดจาก "p" ตัวสุดท้าย (ไม่มี offset, ไม่ตรวจสอบค่า)
        private static string TryParse_PMarker(string text)
        {
            string newString = text.Remove(text.LastIndexOf("\r"));
            string remainingText = newString.Substring(newString.LastIndexOf("p"));
            MatchCollection mc = Regex.Matches(remainingText, @"\d+");
            if (mc.Count == 0) return null;
            return mc[0].Value.TrimStart('0').PadLeft(1, '0');
        }

        // ตัดถึง \r ตัวสุดท้าย เอาเลขหลังเครื่องหมาย p หรือ q ตัวใดก็ตามที่มาทีหลัง (ค่าบวกจับ p ค่าลบจับ q)
        private static string TryParse_PQDual(string text)
        {
            string newString = text.Remove(text.LastIndexOf("\r"));
            int lastOperatorIndex = newString.LastIndexOfAny(new char[] { 'p', 'q' });
            string remainingText = newString.Substring(lastOperatorIndex);
            MatchCollection mc = Regex.Matches(remainingText, @"\d+");
            if (mc.Count == 0) return null;
            return ValidateMarkerValue(mc[0].Value);
        }

        // ตรรกะตรวจสอบค่าที่ QMarker/PQDual ใช้ร่วมกัน: ค่าที่หาร 10 ไม่ลงตัวหรือเกิน 100000 ถือว่าใช้ไม่ได้
        private static string ValidateMarkerValue(string rawValue)
        {
            int val = Int32.Parse(rawValue);
            if (val % 10 != 0 || val > 100000) return null;
            if (val < 10) return "0";
            return rawValue;
        }

        // ตัดข้อความตั้งแต่ marker หน่วย ("KN"/"kg") ตัวสุดท้ายทิ้งก่อน แล้วเอาเลขหลัง \r ตัวสุดท้ายที่เหลือ
        private static string TryParse_UnitTerminated(string text, string unitMarker)
        {
            string newString = text.Remove(text.LastIndexOf(unitMarker));
            string remainingText = newString.Substring(newString.LastIndexOf("\r"));
            MatchCollection mc = Regex.Matches(remainingText, @"\d+");
            if (mc.Count == 0) return null;
            return mc[0].Value.TrimStart('0').PadLeft(1, '0');
        }

        // ตัดถึง ",Kg" ตัวสุดท้าย เอาเลขหลัง "ST,GS," ตัวสุดท้าย
        private static string TryParse_NsmCsv(string text)
        {
            string newString = text.Remove(text.LastIndexOf(",Kg"));
            string remainingText = newString.Substring(newString.LastIndexOf("ST,GS,"));
            MatchCollection mc = Regex.Matches(remainingText, @"\d+");
            if (mc.Count == 0) return null;
            return mc[0].Value.TrimStart('0').PadLeft(1, '0');
        }

        // ตัดถึง \r ตัวสุดท้าย รองรับเครื่องหมายลบ คงเครื่องหมายไว้ถ้าติดลบ ตัดเลข 0 นำหน้าถ้าไม่ติดลบ
        private static string TryParse_SrdSigned(string text)
        {
            string newString = text.Remove(text.LastIndexOf("\r"));
            string remainingText = newString.Substring(newString.LastIndexOf(""));
            MatchCollection mc = Regex.Matches(remainingText, @"-?\d+");
            if (mc.Count == 0) return null;

            string value = mc[0].Value;
            if (!int.TryParse(value, out int weightValue)) return null;
            if (!value.StartsWith("-"))
                value = weightValue.ToString();
            return value;
        }

        // ตามโค้ดจริงใน SRD_Blue_11/03/25: ตัดถึง \r ตัวสุดท้าย แล้วตัดหน้าที่ STX (\x02) ตัวสุดท้าย
        // (ใน branch ต้นทางเขียนเป็น LastIndexOf("") ที่มี STX ซ่อนอยู่ มองไม่เห็นใน editor ต่างจาก SrdSigned ที่ไม่ตัดหน้า)
        private static string TryParse_SrdStxSigned(string text)
        {
            string newString = text.Remove(text.LastIndexOf("\r"));
            string remainingText = newString.Substring(newString.LastIndexOf("\u0002"));
            MatchCollection mc = Regex.Matches(remainingText, @"-?\d+");
            if (mc.Count == 0) return null;

            string value = mc[0].Value;
            if (!int.TryParse(value, out int weightValue)) return null;
            if (!value.StartsWith("-"))
                value = weightValue.ToString();
            return value;
        }

        // รูปแบบข้อมูล "7*0 000000000000": น้ำหนักคือเลขหลัง "*0" ในบรรทัดสมบูรณ์ล่าสุด
        // ต้องมีครบ 12 หลัก (กันบรรทัดที่รับมาไม่ครบ) 6 หลักท้ายเป็นทศนิยม implied จึงตัดทิ้ง
        private static string TryParse_TymFixedWidth(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;

            const int WeightFieldLength = 12;
            const int WeightDecimalPlaces = 6;
            const string marker = "*0";

            string[] lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);

            int lastIndex = lines.Length - 1;
            if (!(text.EndsWith("\n") || text.EndsWith("\r")))
                lastIndex--;

            for (int i = lastIndex; i >= 0; i--)
            {
                if (i < 0 || i >= lines.Length) continue;
                string line = lines[i];
                if (string.IsNullOrEmpty(line)) continue;

                int markerPos = line.LastIndexOf(marker, StringComparison.Ordinal);
                if (markerPos < 0) continue;

                int pos = markerPos + marker.Length;
                while (pos < line.Length && char.IsWhiteSpace(line[pos])) pos++;

                int start = pos;
                while (pos < line.Length && char.IsDigit(line[pos])) pos++;

                if (pos == start) continue;

                string digits = line.Substring(start, pos - start);
                if (digits.Length != WeightFieldLength) continue;

                string integerPart = digits.Substring(0, digits.Length - WeightDecimalPlaces);
                string trimmed = integerPart.TrimStart('0');
                return trimmed.Length == 0 ? "0" : trimmed;
            }

            return null;
        }

        // รูปแบบเดิม/สำรอง: เดิมทีปุ่มอ่านน้ำหนักตัดข้อมูล 7 ตัวอักษรจากตำแหน่งคงที่ (15 ตัวท้ายบัฟเฟอร์)
        // แล้วหาเลขในช่วงนั้น โดยไม่สนใจโครงสร้าง/ตัวคั่นของข้อความเลย พบเป็น dead code ที่ถูก comment
        // ไว้เหมือนกันในเกือบทุก branch (ถูกแทนที่ด้วย parser แบบมีตัวคั่นในหน้าจอไปแล้ว) เก็บไว้เป็นตัวเลือก
        // สำรองเผื่อมีตาชั่งรุ่นเก่าที่ยังพึ่งพาตำแหน่งคงที่แบบนี้อยู่
        private static string TryParse_FixedOffsetTail(string text)
        {
            const int TailLength = 15;
            const int WindowLength = 7;

            if (string.IsNullOrEmpty(text) || text.Length < TailLength) return null;

            string substring = text.Substring(text.Length - TailLength, WindowLength);
            Match m = Regex.Match(substring, @"\d+");
            return m.Success ? m.Value : null;
        }

        // รูปแบบข้อมูล "    1930 " / "    1930U" : แต่ละบรรทัดมีแค่ตัวเลขน้ำหนัก (อาจมีเครื่องหมายลบ) เว้นวรรคหน้า
        // ท้ายบรรทัดเป็นช่องว่าง = นิ่งแล้ว, เป็น "U" = ยังไม่นิ่ง (unstable) ใช้เฉพาะค่าที่นิ่งแล้ว
        // ไม่มี marker ใดๆ จึงใช้บรรทัดสมบูรณ์ล่าสุด (ลงท้ายด้วย \r หรือ \n แล้ว) ที่เป็นตัวเลขล้วนเท่านั้น
        // บรรทัดที่ยังไม่นิ่ง (มี U) รับมาไม่ครบ หรือมีอักขระอื่นปน ข้ามไป
        private static string TryParse_PlainPadded(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;

            string[] lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);

            int lastIndex = lines.Length - 1;
            if (!(text.EndsWith("\n") || text.EndsWith("\r")))
                lastIndex--;

            // บัฟเฟอร์ถูกตัดหัวทิ้งเมื่อยาวเกิน (เช่น tbData เก็บแค่ 50 ตัวอักษร) บรรทัดแรกจึงอาจเหลือแค่ท้ายตัวเลข
            // (เช่น "    1930 " เหลือ "30 ") และดูเหมือนตัวเลขปกติ จึงไม่ใช้บรรทัดแรก (i = 0) เลย
            for (int i = lastIndex; i >= 1; i--)
            {
                // ตาชั่งบางรุ่นส่งอักขระควบคุมที่มองไม่เห็นมาด้วย (เช่น STX/ETX หัวท้ายบรรทัด) ตัดทิ้งก่อนตรวจ
                string line = Regex.Replace(lines[i], @"\p{Cc}", "");
                Match m = Regex.Match(line, @"^\s*(-?)\s*(\d+)\s*$");
                if (!m.Success) continue;

                string trimmed = m.Groups[2].Value.TrimStart('0');
                if (trimmed.Length == 0) return "0";
                return m.Groups[1].Value + trimmed;
            }

            return null;
        }

        private Boolean checkCancelAction()
        {
            if (tbCustomerId.Text == "99RM" || tbCustomerId.Text == "99")
            {
                /* ใส่รหัสยกเลิก
                using (var form = new FCancelPassword())
                {
                    var result = form.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        string password = form.ReturnPassword;
                        if (password == "pdg]bd=yj'")
                        {
                            tbWeightIn.Text = "0.00";
                            tbWeightOut.Text = "0.00";
                            tbWeightTotal.Text = "0.00";
                            tbPricePerTon.Text = "0.00";
                            tbAmount.Text = "0.00";
                            tbAmountVat.Text = "0.00";
                            tbVat.Text = "0.00";
                            return true;
                        }
                        else {
                            return false;
                        }
                    }
                }
                */

                tbWeightIn.Text = "0.00";
                tbWeightOut.Text = "0.00";
                tbWeightTotal.Text = "0.00";
                tbPricePerTon.Text = "0.00";
                tbAmount.Text = "0.00";
                tbAmountVat.Text = "0.00";
                tbVat.Text = "0.00";
                return true;
            }
            return true;
        }

        private void checkResetWeight() {
            if (tbCustomerId.Text == "99RM" || tbCustomerId.Text == "99") {
                tbWeightIn.Text = "0.00";
                tbWeightOut.Text = "0.00";
                tbWeightTotal.Text = "0.00";
                tbPricePerTon.Text = "0.00";
                tbAmount.Text = "0.00";
                tbAmountVat.Text = "0.00";
                tbVat.Text = "0.00";
            }
        }

        private void tbCustomerId_Leave(object sender, EventArgs e)
        {
            checkResetWeight();
            customerIdTextChanged();
        }

        private void tbCustomerName_Leave(object sender, EventArgs e)
        {
            checkResetWeight();
            customerNameTextChanged();
        }

        private void rbMill1_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void rbMill1_Click(object sender, EventArgs e)
        {
            
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked)
            {
                radio.Checked = false;
            }


        }

        private void rbCash_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedCash = radio.Checked;
        }

        private void rbCash_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedCash)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedCash = false;
            }
        }

        private void rbTrans_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedTrans = radio.Checked;
        }

        private void rbTrans_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedTrans)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedTrans = false;
            }
        }

        private void rbCredit_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedCredit = radio.Checked;
        }

        private void rbCredit_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedCredit)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedCredit = false;
            }
        }

        private void rbMill1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedMill1 = radio.Checked;
        }

        private void rbMill1_Click_1(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedMill1)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedMill1 = false;
            }
        }

        private void rbMill2_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedMill2 = radio.Checked;
        }

        private void rbMill2_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedMill2)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedMill2 = false;
            }
        }

        private void rbMill3_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedMill3 = radio.Checked;
        }

        private void rbMill3_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedMill3)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedMill3 = false;
            }
        }

        private void rbCleanStone_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedCleanStone = radio.Checked;
        }

        private void rbCleanStone_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedCleanStone)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedCleanStone = false;
            }
        }

        private void rbCleanWater_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedCleanWater = radio.Checked;
        }

        private void rbCleanWater_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedCleanWater)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedCleanWater = false;
            }
        }

        private void btPrintOut_Click(object sender, EventArgs e)
        {
            if (!checkHistoricalDateConstraint())
                return;

            //เช็คค่าว่าง
            showErrorWeightOutEmty();

            //ปริ้น
            preparePrint(2);
            if (checkDuplicateRunningNumber() && tbId.Text == ""){
                //ไม่ต้องทำไร
            }
            else{
                FPrint f = new FPrint();
                f.ShowDialog();
            }

            //save อัตโนมัติ
            autoSave();
        }

        private void btPrintAll_Click(object sender, EventArgs e)
        {
            if (!checkHistoricalDateConstraint())
                return;

            //เช็คค่าว่าง
            //showErrorWeightInEmty();
            //showErrorWeightOutEmty();

            //ปริ้น
            preparePrint(3);
            if (checkDuplicateRunningNumber() && tbId.Text == ""){
                //ไม่ต้องทำไร
            }
            else {
                FPrint f = new FPrint();
                f.ShowDialog();
            }

            //save อัตโนมัติ
            autoSave();
        }

        private void rbMillNo_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedMillNo = radio.Checked;
        }

        private void rbMillNo_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedMillNo)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedMillNo = false;
            }
        }

        private void rbCleanNo_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            isCheckedCleanNo = radio.Checked;
        }

        private void rbCleanNo_Click(object sender, EventArgs e)
        {
            RadioButton radio = (RadioButton)sender;
            if (radio.Checked && !isCheckedCleanNo)
                radio.Checked = false;
            else
            {
                radio.Checked = true;
                isCheckedCleanNo = false;
            }
        }

        private void showErrorEmtyTextBox(TextBox tb)
        {
            if (string.IsNullOrEmpty(tb.Text) || tb.Text == "0.00")
                MessageBox.Show("' "+ tb.AccessibleName + "' เป็นค่าว่าง กรุณาใส่ข้อมูลให้ครบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void showErrorEmtyComboBox(ComboBox cbb)
        {
            if (string.IsNullOrEmpty(cbb.Text))
                MessageBox.Show("' " + cbb.AccessibleName + "' เป็นค่าว่าง กรุณาใส่ข้อมูลให้ครบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void showErrorEmtyRadioButton(GroupBox gb)
        {
            var rd = gb.Controls.OfType<RadioButton>()
                    .FirstOrDefault(n => n.Checked);
            if(rd == null)
                MessageBox.Show("' " + gb.AccessibleName + "' เป็นค่าว่าง กรุณาใส่ข้อมูลให้ครบ", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void showErrorWeightInEmty() {
            showErrorEmtyRadioButton(groupBox2);
            showErrorEmtyTextBox(tbStoneTypeName);
            showErrorEmtyComboBox(cbbStoneColor);
            showErrorEmtyTextBox(tbCarLicense);
            showErrorEmtyTextBox(tbCarCity);
            showErrorEmtyTextBox(tbWeightIn);
        }

        private void showErrorWeightOutEmty()
        {
            showErrorEmtyRadioButton(groupBox2);
            showErrorEmtyComboBox(cbbStoneColor);
            showErrorEmtyTextBox(tbScoopId);
            showErrorEmtyTextBox(tbScoopName);
            showErrorEmtyRadioButton(groupBox1);
            showErrorEmtyRadioButton(groupBox4);
        }


        private void rbWeightIn_Click(object sender, EventArgs e)
        {
            clickWeightIn();
        }

        private void clickWeightIn()
        {
            ucTruck.BringToFront();
            Utils.ShowWithFade(ucTruck);
            resetMainForm();
            EnableWeightInAndOut();
            getSettingDefault();

            /* สร้างเลข DocNum */
            runningDocNumber();
            /* เช็คเลขที่เอกสาร หากเป็นค่าว่างให้เปิดช่องให้กรอกได้ */
            checkDocNumEmty();
            AfterGetDataFromTable();

            rbWeightIn.Checked = true;
        }

        private void rbWeightOut_Click(object sender, EventArgs e)
        {
            resetMainForm();
            ucTruck.BringToFront();
            ucTruck.Show();

            TableFromDB mf = new TableFromDB(this);
            mf.ShowDialog();
            //ปิดปุ่มอ่านน้ำหนักเข้า
            _btReadInBusinessEnabled = false;
            RefreshReadButtonsEnabledState();
            tbCarLicenseId.Enabled = false;
            tbCarLicense.Enabled = false;
        }

        private void tbDriverId_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void tbDriverName_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbDriverId_Leave(object sender, EventArgs e)
        {
            if (tbDriverId != null && tbDriverId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_driver where รหัสผู้ขับ = '" + tbDriverId.Text + "' and company = '" + Company.Code + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อผู้ขับ"].ToString();
                        tbDriverName.Text = rdStr;
                    }

                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbDriverId.Text = "";
                        tbDriverName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbDriverName.Text = "";
            }
        }

        private void tbDriverName_Leave(object sender, EventArgs e)
        {
            if (tbDriverName != null && tbDriverName.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_driver where ชื่อผู้ขับ = '" + tbDriverName.Text + "'  and company = '" + Company.Code + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["รหัสผู้ขับ"].ToString();
                        tbDriverId.Text = rdStr;
                    }

                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbDriverId.Text = "";
                        tbDriverName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbDriverId.Text = "";
            }
        }

        private void tbCarLicenseId_Leave(object sender, EventArgs e)
        {
            if (tbCarLicenseId != null && tbCarLicenseId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_car_registration where รหัสทะเบียนรถ = '" + tbCarLicenseId.Text + "'  and company = '" + Company.Code + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อทะเบียนรถ"].ToString();
                        tbCarLicense.Text = rdStr;
                    }

                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbCarLicenseId.Text = "";
                        tbCarLicense.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbCarLicense.Text = "";
            }
            getWeightInOnDay(tbCarLicenseId);
        }

        private void tbCarLicense_Leave(object sender, EventArgs e)
        {
            if (tbCarLicense != null && tbCarLicense.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_car_registration where ชื่อทะเบียนรถ = '" + tbCarLicense.Text + "' and company = '" + Company.Code + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["รหัสทะเบียนรถ"].ToString();
                        tbCarLicenseId.Text = rdStr;
                    }

                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbCarLicenseId.Text = "";

                        tbCarLicense.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbCarLicenseId.Text = "";
            }

            getWeightInOnDay(tbCarLicense);
        }

        private void getWeightInOnDay(TextBox tb)
        {
            LogAutoFill("getWeightInOnDay: called from " + (tb != null ? tb.Name : "null")
                + " car=[" + tbCarLicense.Text + "] weightIn=[" + tbWeightIn.Text + "] weightOut=[" + tbWeightOut.Text + "]"
                + " weightInEnabled=" + tbWeightIn.Enabled + " readInEnabled=" + _btReadInBusinessEnabled);

            // ตั้งค่าได้ที่ ucSetting (ค่าเริ่มต้น: ไม่ดึง) — ถ้าปิดไว้จะไม่ดึงน้ำหนักเข้าล่าสุดของรถมาใส่อัตโนมัติเลย
            if (!MainFormSettings.GetAutoFillWeightInEnabled())
            {
                LogAutoFill("getWeightInOnDay: skip - setting off");
                return;
            }

            // ใช้กับทุก permission: ดึงได้เมื่อยังไม่ได้อ่านน้ำหนักเข้า (บิลใหม่) หรือผู้ใช้มีสิทธิ์แก้น้ำหนัก
            // ถ้าอ่านน้ำหนักเข้าไปแล้ว/โหลดบิลเดิม และแก้น้ำหนักเข้าไม่ได้ ให้คงน้ำหนักเข้าเดิมไว้
            if (!tbWeightIn.Enabled && !_btReadInBusinessEnabled)
            {
                LogAutoFill("getWeightInOnDay: skip - weight-in already read / not editable");
                return;
            }

            // ใช้ InvariantCulture เสมอ ไม่งั้นเครื่องที่ตั้งปฏิทินไทยจะได้ปี พ.ศ. (2569-..) แล้วหาไม่เจอ
            string today = DbDate.ToIso(DateTime.Now);
            string carLicense = tbCarLicense.Text.Trim();

            if (tb == null || tb.Text.Trim() == "" || carLicense == "" || !checkZeroStr(tbWeightOut.Text))
            {
                LogAutoFill("getWeightInOnDay: skip - no car license or weight-out already set");
                clearAutoFilledWeightIn();
                return;
            }

            // ใช้น้ำหนักรถจาก "รายการล่าสุดของวัน" ของรถคันนี้ (weight_id มากสุด)
            // ถ้ารายการล่าสุดถูกยกเลิก หรือน้ำหนักรถเป็น 0/NULL ให้ย้อนไปใช้รายการก่อนหน้าของวันเดียวกัน
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT น้ำหนักรถ FROM public.weight WHERE วันที่ = '" + today + "' AND TRIM(ทะเบียนรถ) = '" + carLicense.Replace("'", "''") + "' AND is_cancel IS NOT TRUE ORDER BY weight_id DESC LIMIT 50";

            string found = null;
            bool queryOk = false;
            try
            {
                dl.connect();
                using (OdbcDataReader reader = pgCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        object v = reader["น้ำหนักรถ"];
                        if (v == null || v == DBNull.Value)
                            continue;
                        double ton;
                        if (double.TryParse(v.ToString(), out ton) && ton > 0)
                        {
                            found = tonTokg(v.ToString());
                            break;
                        }
                    }
                }
                queryOk = true;
            }
            catch (Exception ex)
            {
                LogAutoFill("getWeightInOnDay error: " + ex.Message);
            }
            finally
            {
                dl.close();
            }

            LogAutoFill("getWeightInOnDay: date=" + today + " car=" + carLicense + " found=" + (found ?? "(none)"));
            if (found != null)
            {
                tbWeightIn.Text = found;
                _autoFilledWeightIn = found;
                _noWeightInWarnedCar = null;
            }
            else
            {
                clearAutoFilledWeightIn();

                // แจ้งเตือนเมื่อทะเบียนนี้ยังไม่มีรายการชั่งเข้าของวันนี้ (ไม่แจ้งถ้า query error)
                // แจ้งครั้งเดียวต่อทะเบียน เพราะ Leave ของช่องรหัสทะเบียนและช่องทะเบียนเรียกฟังก์ชันนี้ซ้ำกัน
                if (queryOk && carLicense != _noWeightInWarnedCar)
                {
                    _noWeightInWarnedCar = carLicense;
                    MessageBox.Show("ทะเบียนรถ " + carLicense + " ยังไม่มีรายการชั่งเข้าของวันนี้\nระบบจะไม่ได้ดึงน้ำหนักเข้า auto ให้", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // ทะเบียนที่แจ้งเตือน "ยังไม่มีชั่งเข้าของวันนี้" ไปแล้ว กันไม่ให้เด้งซ้ำสำหรับทะเบียนเดิม
        private string _noWeightInWarnedCar = null;

        // เขียน log การดึงน้ำหนักเข้าอัตโนมัติลงไฟล์ autofill_weightin.log ใน AppData เพื่อตรวจว่าทำไมบางครั้งไม่ขึ้น
        private static void LogAutoFill(string msg)
        {
            try
            {
                if (!System.IO.Directory.Exists(Utils.AppDataDir))
                    System.IO.Directory.CreateDirectory(Utils.AppDataDir);
                System.IO.File.AppendAllText(System.IO.Path.Combine(Utils.AppDataDir, "autofill_weightin.log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture) + " " + msg + Environment.NewLine);
            }
            catch (Exception)
            {
            }
        }

        // น้ำหนักเข้าที่ระบบเติมให้อัตโนมัติครั้งล่าสุด ใช้แยกว่าค่าในช่องมาจากการเติมอัตโนมัติหรือผู้ใช้กรอก/อ่านเอง
        private string _autoFilledWeightIn = null;

        // ล้างน้ำหนักเข้าเป็น 0 เฉพาะเมื่อค่าในช่องเป็นค่าที่ระบบเติมให้เอง (เช่น เปลี่ยนทะเบียนเป็นคันที่ไม่มีบิลวันนี้)
        // ถ้าผู้ใช้อ่าน/กรอกน้ำหนักเองไว้แล้ว จะไม่ทับเป็น 0
        private void clearAutoFilledWeightIn()
        {
            if (checkZeroStr(tbWeightIn.Text) || tbWeightIn.Text == _autoFilledWeightIn)
                tbWeightIn.Text = "0.00";
            _autoFilledWeightIn = null;
        }

        private void tbScoopId_Leave(object sender, EventArgs e)
        {
            if (tbScoopId != null && tbScoopId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_scoop where รหัสผู้ตัก = '" + tbScoopId.Text + "' and company = '"+ Company.Code + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อผู้ตัก"].ToString();
                        tbScoopName.Text = rdStr;
                    }

                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbScoopId.Text = "";
                        tbScoopName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbScoopName.Text = "";
            }
        }

        private void tbScoopName_Leave(object sender, EventArgs e)
        {
            if (tbScoopName != null && tbScoopName.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT * FROM public.base_scoop where ชื่อผู้ตัก = '" + tbScoopName.Text + "' and company = '" + Company.Code + "' ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["รหัสผู้ตัก"].ToString();
                        tbScoopId.Text = rdStr;
                    }
                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbScoopId.Text = "";
                        tbScoopName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbScoopId.Text = "";
            }
        }

        private async void btRefresh_Click(object sender, EventArgs e)
        {

            // ดาวน์โหลดการตั้งค่าล่าสุดด้วย logic เดียวกับ btDLSetting_Click ใน ucBackup
            try
            {
                bool downloaded = await ucBackup.DownloadSettingAsync(this);
                if (downloaded)
                {
                    /* autoComplete ผู้ตัก */
                    autoCompleteSettingByCompany(tbScoopId, "รหัสผู้ตัก", "base_scoop");
                    autoCompleteSettingByCompany(tbScoopName, "ชื่อผู้ตัก", "base_scoop");

                    /* autoComplete ลูกค้า */
                    autoCompleteSettingByWeightType(tbCustomerId, "รหัสลูกค้า", "base_customer");
                    autoCompleteSettingByWeightType(tbCustomerName, "ชื่อลูกค้า", "base_customer");

                    /* autoComplete ผู้ขับ */
                    autoCompleteSettingByCompany(tbDriverId, "รหัสผู้ขับ", "base_driver");
                    autoCompleteSettingByCompany(tbDriverName, "ชื่อผู้ขับ", "base_driver");

                    /* autoComplete ทะเบียนรถ */
                    autoCompleteSettingByCompany(tbCarLicenseId, "รหัสทะเบียนรถ", "base_car_registration");
                    autoCompleteSettingByCompany(tbCarLicense, "ชื่อทะเบียนรถ", "base_car_registration");

                    autoCompleteSettingByWeightType(tbMillId, "รหัสโรงโม่", "base_mill");
                    autoCompleteSettingByWeightType(tbMillName, "ชื่อโรงโม่", "base_mill");

                    autoCompleteSettingByWeightType(tbSiteId, "base_site_id", "base_site");
                    autoCompleteSettingByWeightType(tbSiteName, "base_site_name", "base_site");

                    autoCompleteSettingInactive(tbStoneTypeId, "รหัสหิน", "base_stone_type");
                    autoCompleteSettingInactive(tbStoneTypeName, "ชื่อหิน", "base_stone_type");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ดาวน์โหลดการตั้งค่าไม่สำเร็จ: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void getAndCalQ()
        {
            //sql
            OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
            pgCommand.CommandText = "SELECT ค่าคำนวณคิว FROM public.base_stone_type where ชื่อหิน = '" + tbStoneTypeName.Text + "' ";
            try
            {
                dl.connect();
                OdbcDataReader reader = pgCommand.ExecuteReader();
                while (reader.Read())
                {
                    string rdStr = reader["ค่าคำนวณคิว"].ToString();
                    strCalQ = rdStr;
                }
            }
            catch (Exception)
            {
            }
            dl.close();

            //Weight.StoneColor = getPrintFromDB("base_stone_type", "ประเภทหิน", "ชื่อหิน", cbbStoneType.Text);
            //คำนวณค่าคิว
            calculatenumQ();

        }


        private void tbStoneTypeId_Leave(object sender, EventArgs e)
        {
            if (tbStoneTypeId != null && tbStoneTypeId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT ชื่อหิน FROM public.base_stone_type where รหัสหิน = '" + tbStoneTypeId.Text + "' and inactive = false ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อหิน"].ToString();
                        tbStoneTypeName.Text = rdStr;
                    }
                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbStoneTypeId.Text = "";
                        tbStoneTypeName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbStoneTypeName.Text = "";
            }

            getAndCalQ();
        }

        private void tbStoneTypeName_Leave(object sender, EventArgs e)
        {
            if (tbStoneTypeName != null && tbStoneTypeName.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT รหัสหิน FROM public.base_stone_type where ชื่อหิน = '" + tbStoneTypeName.Text + "' and inactive = false ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["รหัสหิน"].ToString();
                        tbStoneTypeId.Text = rdStr;
                    }
                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbStoneTypeId.Text = "";
                        tbStoneTypeName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbStoneTypeId.Text = "";
            }

            getAndCalQ();
        }

        private void tbMillId_Leave(object sender, EventArgs e)
        {
            if (tbMillId != null && tbMillId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT ชื่อโรงโม่ FROM public.base_mill where รหัสโรงโม่ = '" + tbMillId.Text + "' and (weight_type = 2 or weight_type = 3) ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["ชื่อโรงโม่"].ToString();
                        tbMillName.Text = rdStr;
                    }
                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbMillId.Text = "";
                        tbMillName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbMillName.Text = "";
            }
        }

        private void tbMillName_Leave(object sender, EventArgs e)
        {
            if (tbMillName != null && tbMillName.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT รหัสโรงโม่ FROM public.base_mill where ชื่อโรงโม่ = '" + tbMillName.Text + "' and (weight_type = 2 or weight_type = 3) ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["รหัสโรงโม่"].ToString();
                        tbMillId.Text = rdStr;
                    }
                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbMillId.Text = "";
                        tbMillName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbMillId.Text = "";
            }
        }

        private void tbSiteId_Leave(object sender, EventArgs e)
        {
            if (tbSiteId != null && tbSiteId.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT base_site_name FROM public.base_site where base_site_id = '" + tbSiteId.Text + "' and (weight_type = 2 or weight_type = 3) ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["base_site_name"].ToString();
                        tbSiteName.Text = rdStr;
                    }
                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbSiteId.Text = "";
                        tbSiteName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbSiteName.Text = "";
            }
        }

        private void tbSiteName_Leave(object sender, EventArgs e)
        {
            if (tbSiteName != null && tbSiteName.Text != "")
            {
                //sql
                OdbcCommand pgCommand = (OdbcCommand)dl.sqlConn().CreateCommand();
                pgCommand.CommandText = "SELECT base_site_id FROM public.base_site where base_site_name = '" + tbSiteName.Text + "' and (weight_type = 2 or weight_type = 3) ";
                try
                {
                    dl.connect();
                    OdbcDataReader reader = pgCommand.ExecuteReader();
                    while (reader.Read())
                    {
                        string rdStr = reader["base_site_id"].ToString();
                        tbSiteId.Text = rdStr;
                    }
                    //sql รีเซตค่าหากหาข้อมูลไม่เจอ
                    if (!reader.HasRows)
                    {
                        tbSiteId.Text = "";
                        tbSiteName.Text = "";
                    }
                }
                catch (Exception)
                {
                }
                dl.close();
            }
            else
            {
                tbSiteId.Text = "";
            }
        }

        private void tbWeightIn_Leave(object sender, EventArgs e)
        {
            checkNumWeightError(tbWeightIn);
        }

        private void tbWeightOut_Leave(object sender, EventArgs e)
        {
            checkNumWeightError(tbWeightOut);
        }

        private void checkNumWeightError(TextBox tb)
        {
            if (tb.Text.Length < 5 && !checkZeroStr(tb.Text))
            {
                MessageBox.Show("ช่อง " + tb.AccessibleName + "มีน้ำหนักน้อยเกินไป กรุณากรอกข้อมูลใหม่", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb.Focus();
            }
            else if (tb.Text.Length == 5)
            {
                char lastNumber = tb.Text[4];
                if (lastNumber != '0')
                {
                    MessageBox.Show("ช่อง " + tb.AccessibleName + "ไม่ได้ลงท้ายด้วย 0 กรุณากรอกข้อมูลใหม่", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tb.Text = "0.00";
                    tb.Focus();
                }
            }
            else if (tb.Text.Length > 5)
            {
                MessageBox.Show("ช่อง " + tb.AccessibleName + "มีน้ำหนักเกิน กรุณากรอกข้อมูลใหม่", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb.Text = "0.00";
                tb.Focus();
            }

        }

    }
}
