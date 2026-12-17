namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCalc = new Button();
            lblTotal = new Label();
            rdoLarge = new RadioButton();
            rdoMedium = new RadioButton();
            chkPearl = new CheckBox();
            chkCoconut = new CheckBox();
            chkPudding = new CheckBox();
            chkYakult = new CheckBox();
            rdoNoIce = new RadioButton();
            rdoLessIce = new RadioButton();
            rdoMoreIce = new RadioButton();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            button1 = new Button();
            label1 = new Label();
            checkBox1 = new CheckBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(108, 158);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(84, 35);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "總價";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(180, 196);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 24);
            lblTotal.TabIndex = 3;
            // 
            // rdoLarge
            // 
            rdoLarge.AutoSize = true;
            rdoLarge.Location = new Point(6, 40);
            rdoLarge.Name = "rdoLarge";
            rdoLarge.Size = new Size(93, 28);
            rdoLarge.TabIndex = 4;
            rdoLarge.TabStop = true;
            rdoLarge.Text = "大杯 80";
            rdoLarge.UseVisualStyleBackColor = true;
            rdoLarge.CheckedChanged += rdoLarge_CheckedChanged;
            // 
            // rdoMedium
            // 
            rdoMedium.AutoSize = true;
            rdoMedium.Location = new Point(5, 72);
            rdoMedium.Name = "rdoMedium";
            rdoMedium.Size = new Size(93, 28);
            rdoMedium.TabIndex = 5;
            rdoMedium.TabStop = true;
            rdoMedium.Text = "中杯 60";
            rdoMedium.UseVisualStyleBackColor = true;
            rdoMedium.CheckedChanged += rdoMedium_CheckedChanged;
            // 
            // chkPearl
            // 
            chkPearl.AutoSize = true;
            chkPearl.Location = new Point(335, 49);
            chkPearl.Name = "chkPearl";
            chkPearl.Size = new Size(103, 28);
            chkPearl.TabIndex = 6;
            chkPearl.Text = "珍珠+10";
            chkPearl.UseVisualStyleBackColor = true;
            // 
            // chkCoconut
            // 
            chkCoconut.AutoSize = true;
            chkCoconut.Location = new Point(335, 80);
            chkCoconut.Name = "chkCoconut";
            chkCoconut.Size = new Size(103, 28);
            chkCoconut.TabIndex = 7;
            chkCoconut.Text = "椰果+10";
            chkCoconut.UseVisualStyleBackColor = true;
            // 
            // chkPudding
            // 
            chkPudding.AutoSize = true;
            chkPudding.Location = new Point(335, 114);
            chkPudding.Name = "chkPudding";
            chkPudding.Size = new Size(103, 28);
            chkPudding.TabIndex = 8;
            chkPudding.Text = "布丁+15";
            chkPudding.UseVisualStyleBackColor = true;
            // 
            // chkYakult
            // 
            chkYakult.AutoSize = true;
            chkYakult.Location = new Point(335, 148);
            chkYakult.Name = "chkYakult";
            chkYakult.Size = new Size(103, 28);
            chkYakult.TabIndex = 9;
            chkYakult.Text = "多多+15";
            chkYakult.UseVisualStyleBackColor = true;
            chkYakult.CheckedChanged += checkBox4_CheckedChanged;
            // 
            // rdoNoIce
            // 
            rdoNoIce.AutoSize = true;
            rdoNoIce.Location = new Point(6, 31);
            rdoNoIce.Name = "rdoNoIce";
            rdoNoIce.Size = new Size(66, 28);
            rdoNoIce.TabIndex = 10;
            rdoNoIce.TabStop = true;
            rdoNoIce.Text = "去冰";
            rdoNoIce.UseVisualStyleBackColor = true;
            // 
            // rdoLessIce
            // 
            rdoLessIce.AutoSize = true;
            rdoLessIce.Location = new Point(6, 55);
            rdoLessIce.Name = "rdoLessIce";
            rdoLessIce.Size = new Size(66, 28);
            rdoLessIce.TabIndex = 11;
            rdoLessIce.TabStop = true;
            rdoLessIce.Text = "少冰";
            rdoLessIce.UseVisualStyleBackColor = true;
            // 
            // rdoMoreIce
            // 
            rdoMoreIce.AutoSize = true;
            rdoMoreIce.Location = new Point(6, 83);
            rdoMoreIce.Name = "rdoMoreIce";
            rdoMoreIce.Size = new Size(66, 28);
            rdoMoreIce.TabIndex = 12;
            rdoMoreIce.TabStop = true;
            rdoMoreIce.Text = "多冰";
            rdoMoreIce.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoLarge);
            groupBox1.Controls.Add(rdoMedium);
            groupBox1.Location = new Point(108, 49);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 100);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "杯子";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rdoNoIce);
            groupBox2.Controls.Add(rdoLessIce);
            groupBox2.Controls.Add(rdoMoreIce);
            groupBox2.Location = new Point(468, 49);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(200, 117);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "冰塊";
            // 
            // button1
            // 
            button1.Location = new Point(233, 155);
            button1.Name = "button1";
            button1.Size = new Size(75, 38);
            button1.TabIndex = 15;
            button1.Text = "清除";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(48, 24);
            label1.TabIndex = 16;
            label1.Text = "飲料";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(335, 182);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(122, 28);
            checkBox1.TabIndex = 17;
            checkBox1.Text = "冰淇淋+20";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 379);
            Controls.Add(checkBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(chkYakult);
            Controls.Add(chkPudding);
            Controls.Add(chkCoconut);
            Controls.Add(chkPearl);
            Controls.Add(lblTotal);
            Controls.Add(btnCalc);
            Font = new Font("Microsoft JhengHei UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "43050224陳漢森";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnCalc;
        private Label lblTotal;
        private RadioButton rdoLarge;
        private RadioButton rdoMedium;
        private CheckBox chkPearl;
        private CheckBox chkCoconut;
        private CheckBox chkPudding;
        private CheckBox chkYakult;
        private RadioButton rdoNoIce;
        private RadioButton rdoLessIce;
        private RadioButton rdoMoreIce;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button button1;
        private Label label1;
        private CheckBox checkBox1;
    }
}
