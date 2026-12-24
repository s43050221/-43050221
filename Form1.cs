namespace 陳治魁43050221
{
    public partial class Form1 : Form
    {

        // 創造店家陣列與亂數工具
        string[] shops = { "7-11", "全家", "麥當勞", "必勝客", "八方雲集", "丹丹漢堡" };
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        // 把預設店家放進 ListBox
        private void Form1_Load(object sender, EventArgs e)
        {
            tmrRoll.Interval = 10;      // 設定計時器每 0.01 秒執行一次
            foreach (string shop in shops)
            {
                lstShops.Items.Add(shop);
            }
        }

        // 按開始：啟動計時器
        private void btnStart_Click(object sender, EventArgs e)
        {
            tmrRoll.Start();
        }

        // 從清單裡隨機抽籤
        private void tmrRoll_Tick(object sender, EventArgs e)
        {
            // 確認清單裡還有店家
            if (lstShops.Items.Count > 0)
            {
                // 產生 0 到「清單總數 - 1」之間的隨機數字
                int index = rnd.Next(0, lstShops.Items.Count);
                // 抓出該位置的店名顯示在畫面上
                lblResult.Text = lstShops.Items[index].ToString();
            }
        }

        // 按停：停止計時器
        private void btnStop_Click(object sender, EventArgs e)
        {
            tmrRoll.Stop();
        }

        // 按新增：把輸入框裡的店名加進清單
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // 檢查輸入框是不是空的
            if (txtNewShop.Text != "")
            {
                lstShops.Items.Add(txtNewShop.Text);
                // 新增完順便清空輸入框
                txtNewShop.Text = "";
            }
        }

        // 按刪除：把從清單裡選取的店家移除
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 檢查有沒有在 ListBox 點選店家（-1 代表沒選）
            if (lstShops.SelectedIndex != -1)
            {
                lstShops.Items.RemoveAt(lstShops.SelectedIndex);
            }
        }
    }
}
