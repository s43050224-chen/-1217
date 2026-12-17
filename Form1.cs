namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
            public Form1()
            {
                InitializeComponent();
            }
            int price = 0;
            private void rdoMedium_CheckedChanged(object sender, EventArgs e)
            {

            }

            private void rdoLarge_CheckedChanged(object sender, EventArgs e)
            {

            }

            private void btnCalc_Click(object sender, EventArgs e)
            {
                int price = 0; // 宣告整數變數用來儲存飲料價格，預設為 0
                if (rdoMedium.Checked) // 有沒有勾選中杯選項
                {
                    price = 60; // 勾選中杯，將價格設為 60
                }
                else if (rdoLarge.Checked) // 有沒有勾選大杯選項
                {
                    price = 80; // 勾選大杯，將價格設為 80
                }
                else // 如果中杯和大杯都沒有被勾選
                {
                    lblTotal.Text = "請先選擇杯型"; //顯示請先選擇的訊息
                    return; 
                }

                // 檢查有沒有勾選珍珠，有的話總價加 10
                if (chkPearl.Checked)
                {
                    price = price + 10;
                }

                // 檢查有沒有勾選椰果，有的話總價加 10
                if (chkCoconut.Checked)
                {
                    price = price + 10;
                }

                //檢查有沒有勾選布丁，有的話總價加 15
                if (chkPudding.Checked)
                {
                    price = price + 15;
                }

                // 檢查有沒有勾選多多，有的話總價加 15
                if (chkYakult.Checked)
                {
                    price = price + 15;
                }
                if(checkBox1.Checked)//我自己加的小地方(檢查有沒有勾選冰淇淋，有的話總價加 20)
            {
                    price = price + 20;
                }
                // 檢查冰塊選項（去冰、少冰、多冰）是否完全沒被選擇
                if (!rdoNoIce.Checked && !rdoLessIce.Checked && !rdoMoreIce.Checked)
                {
                    lblTotal.Text = "請先選擇冰塊"; // 若冰塊沒選，顯示訊息
                    return;
                }
                // 計算好的 price 顯示總價結果
                lblTotal.Text = "總價：" + price + " 元";
            }

            private void checkBox4_CheckedChanged(object sender, EventArgs e)
            {

            }

            private void Form1_Load(object sender, EventArgs e)
            {

            }

            private void button1_Click(object sender, EventArgs e)
            {
                // 清除杯子（將兩個 RadioButton 的 Checked 設為 false）
                rdoMedium.Checked = false;
                rdoLarge.Checked = false;

                // 清除加料（將所有 CheckBox 的 Checked 設為 false）
                chkPearl.Checked = false;
                chkCoconut.Checked = false;
                chkPudding.Checked = false;
                chkYakult.Checked = false;

                // 清除冰塊（將所有冰塊 RadioButton 的 Checked 設為 false）
                rdoNoIce.Checked = false;
                rdoLessIce.Checked = false;
                rdoMoreIce.Checked = false;

                // 顯示總價的標籤恢復成預設提示或空白
                lblTotal.Text = "請點選飲料與加料";
            }
    }
}
