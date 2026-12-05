namespace DelayOrderPrice
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.resulttb = new System.Windows.Forms.TextBox();
            this.clearbtn = new System.Windows.Forms.Button();
            this.shbtn = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.timelb = new System.Windows.Forms.Label();
            this.groupPrice = new System.Windows.Forms.GroupBox();
            this.nppb = new System.Windows.Forms.PictureBox();
            this.bppb = new System.Windows.Forms.PictureBox();
            this.sppb = new System.Windows.Forms.PictureBox();
            this.pdcb2 = new System.Windows.Forms.CheckBox();
            this.newpricelb2 = new System.Windows.Forms.Label();
            this.buypricelb = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.newtb = new System.Windows.Forms.TextBox();
            this.buytb = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.sellpricelb = new System.Windows.Forms.Label();
            this.differencetb = new System.Windows.Forms.TextBox();
            this.selltb = new System.Windows.Forms.TextBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.autocancelcb = new System.Windows.Forms.CheckBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.sellpb = new System.Windows.Forms.PictureBox();
            this.label6 = new System.Windows.Forms.Label();
            this.selladdrtb = new System.Windows.Forms.TextBox();
            this.buypb = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.buyaddrtb = new System.Windows.Forms.TextBox();
            this.IsMouseCB = new System.Windows.Forms.CheckBox();
            this.ButtonBox = new System.Windows.Forms.GroupBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.timetb = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.sleeptimetb = new System.Windows.Forms.TextBox();
            this.groupPrice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nppb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bppb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sppb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sellpb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.buypb)).BeginInit();
            this.ButtonBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // resulttb
            // 
            this.resulttb.BackColor = System.Drawing.SystemColors.ControlLightLight;
            resources.ApplyResources(this.resulttb, "resulttb");
            this.resulttb.Name = "resulttb";
            this.resulttb.ReadOnly = true;
            // 
            // clearbtn
            // 
            resources.ApplyResources(this.clearbtn, "clearbtn");
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // shbtn
            // 
            resources.ApplyResources(this.shbtn, "shbtn");
            this.shbtn.Name = "shbtn";
            this.shbtn.UseVisualStyleBackColor = true;
            this.shbtn.Click += new System.EventHandler(this.shbtn_Click);
            // 
            // checkBox1
            // 
            resources.ApplyResources(this.checkBox1, "checkBox1");
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // checkBox2
            // 
            resources.ApplyResources(this.checkBox2, "checkBox2");
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // timelb
            // 
            resources.ApplyResources(this.timelb, "timelb");
            this.timelb.Name = "timelb";
            // 
            // groupPrice
            // 
            this.groupPrice.Controls.Add(this.sleeptimetb);
            this.groupPrice.Controls.Add(this.label1);
            this.groupPrice.Controls.Add(this.nppb);
            this.groupPrice.Controls.Add(this.bppb);
            this.groupPrice.Controls.Add(this.sppb);
            this.groupPrice.Controls.Add(this.pdcb2);
            this.groupPrice.Controls.Add(this.newpricelb2);
            this.groupPrice.Controls.Add(this.buypricelb);
            this.groupPrice.Controls.Add(this.label9);
            this.groupPrice.Controls.Add(this.label8);
            this.groupPrice.Controls.Add(this.label7);
            this.groupPrice.Controls.Add(this.newtb);
            this.groupPrice.Controls.Add(this.buytb);
            this.groupPrice.Controls.Add(this.label2);
            this.groupPrice.Controls.Add(this.sellpricelb);
            this.groupPrice.Controls.Add(this.differencetb);
            this.groupPrice.Controls.Add(this.selltb);
            this.groupPrice.Controls.Add(this.comboBox2);
            resources.ApplyResources(this.groupPrice, "groupPrice");
            this.groupPrice.Name = "groupPrice";
            this.groupPrice.TabStop = false;
            // 
            // nppb
            // 
            this.nppb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nppb.Image = global::DelayOrderPrice.Properties.Resources.spy;
            resources.ApplyResources(this.nppb, "nppb");
            this.nppb.Name = "nppb";
            this.nppb.TabStop = false;
            this.nppb.MouseDown += new System.Windows.Forms.MouseEventHandler(this.nppb_MouseDown);
            this.nppb.MouseUp += new System.Windows.Forms.MouseEventHandler(this.nppb_MouseUp);
            // 
            // bppb
            // 
            this.bppb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.bppb.Image = global::DelayOrderPrice.Properties.Resources.spy;
            resources.ApplyResources(this.bppb, "bppb");
            this.bppb.Name = "bppb";
            this.bppb.TabStop = false;
            this.bppb.MouseDown += new System.Windows.Forms.MouseEventHandler(this.bppb_MouseDown);
            this.bppb.MouseUp += new System.Windows.Forms.MouseEventHandler(this.bppb_MouseUp);
            // 
            // sppb
            // 
            this.sppb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sppb.Image = global::DelayOrderPrice.Properties.Resources.spy;
            resources.ApplyResources(this.sppb, "sppb");
            this.sppb.Name = "sppb";
            this.sppb.TabStop = false;
            this.sppb.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sppb_MouseDown);
            this.sppb.MouseUp += new System.Windows.Forms.MouseEventHandler(this.sppb_MouseUp);
            // 
            // pdcb2
            // 
            resources.ApplyResources(this.pdcb2, "pdcb2");
            this.pdcb2.Name = "pdcb2";
            this.pdcb2.UseVisualStyleBackColor = true;
            // 
            // newpricelb2
            // 
            resources.ApplyResources(this.newpricelb2, "newpricelb2");
            this.newpricelb2.Name = "newpricelb2";
            // 
            // buypricelb
            // 
            resources.ApplyResources(this.buypricelb, "buypricelb");
            this.buypricelb.Name = "buypricelb";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // newtb
            // 
            resources.ApplyResources(this.newtb, "newtb");
            this.newtb.Name = "newtb";
            // 
            // buytb
            // 
            resources.ApplyResources(this.buytb, "buytb");
            this.buytb.Name = "buytb";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // sellpricelb
            // 
            resources.ApplyResources(this.sellpricelb, "sellpricelb");
            this.sellpricelb.Name = "sellpricelb";
            // 
            // differencetb
            // 
            resources.ApplyResources(this.differencetb, "differencetb");
            this.differencetb.Name = "differencetb";
            // 
            // selltb
            // 
            resources.ApplyResources(this.selltb, "selltb");
            this.selltb.Name = "selltb";
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            resources.ApplyResources(this.comboBox2, "comboBox2");
            this.comboBox2.Name = "comboBox2";
            // 
            // autocancelcb
            // 
            resources.ApplyResources(this.autocancelcb, "autocancelcb");
            this.autocancelcb.Name = "autocancelcb";
            this.autocancelcb.UseVisualStyleBackColor = true;
            this.autocancelcb.CheckedChanged += new System.EventHandler(this.autocancelcb_CheckedChanged);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // sellpb
            // 
            this.sellpb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sellpb.Image = global::DelayOrderPrice.Properties.Resources.spy;
            resources.ApplyResources(this.sellpb, "sellpb");
            this.sellpb.Name = "sellpb";
            this.sellpb.TabStop = false;
            this.sellpb.MouseDown += new System.Windows.Forms.MouseEventHandler(this.sellpb_MouseDown);
            this.sellpb.MouseUp += new System.Windows.Forms.MouseEventHandler(this.sellpb_MouseUp);
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // selladdrtb
            // 
            resources.ApplyResources(this.selladdrtb, "selladdrtb");
            this.selladdrtb.Name = "selladdrtb";
            // 
            // buypb
            // 
            this.buypb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buypb.Image = global::DelayOrderPrice.Properties.Resources.spy;
            resources.ApplyResources(this.buypb, "buypb");
            this.buypb.Name = "buypb";
            this.buypb.TabStop = false;
            this.buypb.MouseDown += new System.Windows.Forms.MouseEventHandler(this.buypb_MouseDown);
            this.buypb.MouseUp += new System.Windows.Forms.MouseEventHandler(this.buypb_MouseUp);
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // buyaddrtb
            // 
            resources.ApplyResources(this.buyaddrtb, "buyaddrtb");
            this.buyaddrtb.Name = "buyaddrtb";
            // 
            // IsMouseCB
            // 
            resources.ApplyResources(this.IsMouseCB, "IsMouseCB");
            this.IsMouseCB.Checked = true;
            this.IsMouseCB.CheckState = System.Windows.Forms.CheckState.Checked;
            this.IsMouseCB.Name = "IsMouseCB";
            this.IsMouseCB.UseVisualStyleBackColor = true;
            this.IsMouseCB.CheckedChanged += new System.EventHandler(this.IsMouseCB_CheckedChanged);
            // 
            // ButtonBox
            // 
            this.ButtonBox.Controls.Add(this.selladdrtb);
            this.ButtonBox.Controls.Add(this.buyaddrtb);
            this.ButtonBox.Controls.Add(this.sellpb);
            this.ButtonBox.Controls.Add(this.label5);
            this.ButtonBox.Controls.Add(this.buypb);
            this.ButtonBox.Controls.Add(this.label6);
            resources.ApplyResources(this.ButtonBox, "ButtonBox");
            this.ButtonBox.Name = "ButtonBox";
            this.ButtonBox.TabStop = false;
            // 
            // checkBox3
            // 
            resources.ApplyResources(this.checkBox3, "checkBox3");
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // timetb
            // 
            resources.ApplyResources(this.timetb, "timetb");
            this.timetb.Name = "timetb";
            // 
            // label12
            // 
            resources.ApplyResources(this.label12, "label12");
            this.label12.Name = "label12";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // sleeptimetb
            // 
            resources.ApplyResources(this.sleeptimetb, "sleeptimetb");
            this.sleeptimetb.Name = "sleeptimetb";
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label12);
            this.Controls.Add(this.timetb);
            this.Controls.Add(this.checkBox3);
            this.Controls.Add(this.ButtonBox);
            this.Controls.Add(this.IsMouseCB);
            this.Controls.Add(this.autocancelcb);
            this.Controls.Add(this.timelb);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.groupPrice);
            this.Controls.Add(this.shbtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.resulttb);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.groupPrice.ResumeLayout(false);
            this.groupPrice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nppb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bppb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sppb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sellpb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.buypb)).EndInit();
            this.ButtonBox.ResumeLayout(false);
            this.ButtonBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox resulttb;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Button shbtn;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Label timelb;
        private System.Windows.Forms.GroupBox groupPrice;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox newtb;
        private System.Windows.Forms.TextBox buytb;
        private System.Windows.Forms.Label sellpricelb;
        private System.Windows.Forms.TextBox differencetb;
        private System.Windows.Forms.TextBox selltb;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label newpricelb2;
        private System.Windows.Forms.Label buypricelb;
        private System.Windows.Forms.CheckBox autocancelcb;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.PictureBox sellpb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox selladdrtb;
        private System.Windows.Forms.PictureBox buypb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox buyaddrtb;
        private System.Windows.Forms.CheckBox IsMouseCB;
        private System.Windows.Forms.GroupBox ButtonBox;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.TextBox timetb;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.CheckBox pdcb2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox nppb;
        private System.Windows.Forms.PictureBox bppb;
        private System.Windows.Forms.PictureBox sppb;
        private System.Windows.Forms.TextBox sleeptimetb;
        private System.Windows.Forms.Label label1;
    }
}

