namespace GameMirrorBotTest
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
            button1 = new Button();
            button2 = new Button();
            exePath = new TextBox();
            button3 = new Button();
            button4 = new Button();
            numCount = new NumericUpDown();
            clientList = new ListView();
            colIndex = new ColumnHeader();
            colPid = new ColumnHeader();
            colStatus = new ColumnHeader();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            SuspendLayout();
            //
            // button1
            //
            button1.Location = new Point(12, 151);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "添加客户端";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            //
            // numCount
            //
            numCount.Location = new Point(112, 151);
            numCount.Name = "numCount";
            numCount.Size = new Size(60, 27);
            numCount.TabIndex = 1;
            numCount.Minimum = 1;
            numCount.Maximum = 999;
            numCount.Value = 1;
            //
            // button2
            //
            button2.Location = new Point(409, 151);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 1;
            button2.Text = "移除客户端";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            //
            // button4
            //
            button4.Location = new Point(509, 151);
            button4.Name = "button4";
            button4.Size = new Size(142, 29);
            button4.TabIndex = 2;
            button4.Text = "关闭全部客户端";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            //
            // exePath
            //
            exePath.Location = new Point(112, 40);
            exePath.Name = "exePath";
            exePath.Size = new Size(539, 27);
            exePath.TabIndex = 2;
            //
            // button3
            //
            button3.Location = new Point(12, 40);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 3;
            button3.Text = "选择 EXE";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            //
            // clientList
            //
            clientList.Columns.AddRange(new ColumnHeader[] { colIndex, colPid, colStatus });
            clientList.FullRowSelect = true;
            clientList.GridLines = true;
            clientList.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            clientList.Location = new Point(12, 190);
            clientList.Name = "clientList";
            clientList.Size = new Size(639, 200);
            clientList.TabIndex = 4;
            clientList.UseCompatibleStateImageBehavior = false;
            clientList.View = View.Details;
            //
            // colIndex
            //
            colIndex.Text = "序号";
            colIndex.Width = 60;
            //
            // colPid
            //
            colPid.Text = "PID";
            colPid.Width = 100;
            //
            // colStatus
            //
            colStatus.Text = "状态";
            colStatus.Width = 200;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(12, 84);
            label1.Name = "label1";
            label1.Size = new Size(167, 20);
            label1.TabIndex = 5;
            label1.Text = "启动参数: -batchmode -nographics";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(clientList);
            Controls.Add(button3);
            Controls.Add(exePath);
            Controls.Add(button4);
            Controls.Add(button2);
            Controls.Add(numCount);
            Controls.Add(button1);
            Name = "Form1";
            Text = "无头启动工具";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private TextBox exePath;
        private Button button3;
        private Button button4;
        private NumericUpDown numCount;
        private ListView clientList;
        private ColumnHeader colIndex;
        private ColumnHeader colPid;
        private ColumnHeader colStatus;
        private Label label1;
    }
}
