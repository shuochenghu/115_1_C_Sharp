namespace PassByValueDemo
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelOriginal;
        private System.Windows.Forms.Label labelModified;
        private System.Windows.Forms.Label labelEditing;
        private System.Windows.Forms.TextBox txtOriginalValue;
        private System.Windows.Forms.Button btnStart;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.labelOriginal = new System.Windows.Forms.Label();
            this.labelModified = new System.Windows.Forms.Label();
            this.labelEditing = new System.Windows.Forms.Label();
            this.txtOriginalValue = new System.Windows.Forms.TextBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.lblModifiedValue = new System.Windows.Forms.Label();
            this.lblEditingValue = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelOriginal
            // 
            this.labelOriginal.AutoSize = true;
            this.labelOriginal.Location = new System.Drawing.Point(112, 76);
            this.labelOriginal.Name = "labelOriginal";
            this.labelOriginal.Size = new System.Drawing.Size(200, 46);
            this.labelOriginal.TabIndex = 0;
            this.labelOriginal.Text = "原本的值：";
            // 
            // labelModified
            // 
            this.labelModified.AutoSize = true;
            this.labelModified.Location = new System.Drawing.Point(40, 228);
            this.labelModified.Name = "labelModified";
            this.labelModified.Size = new System.Drawing.Size(272, 46);
            this.labelModified.TabIndex = 1;
            this.labelModified.Text = "修改過後的值：";
            // 
            // labelEditing
            // 
            this.labelEditing.AutoSize = true;
            this.labelEditing.Location = new System.Drawing.Point(76, 145);
            this.labelEditing.Name = "labelEditing";
            this.labelEditing.Size = new System.Drawing.Size(236, 46);
            this.labelEditing.TabIndex = 5;
            this.labelEditing.Text = "修改中的值：";
            // 
            // txtOriginalValue
            // 
            this.txtOriginalValue.Location = new System.Drawing.Point(340, 73);
            this.txtOriginalValue.Name = "txtOriginalValue";
            this.txtOriginalValue.Size = new System.Drawing.Size(180, 53);
            this.txtOriginalValue.TabIndex = 2;
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(216, 377);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(261, 80);
            this.btnStart.TabIndex = 4;
            this.btnStart.Text = "開始";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // lblModifiedValue
            // 
            this.lblModifiedValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblModifiedValue.Location = new System.Drawing.Point(340, 228);
            this.lblModifiedValue.Name = "lblModifiedValue";
            this.lblModifiedValue.Size = new System.Drawing.Size(180, 53);
            this.lblModifiedValue.TabIndex = 3;
            this.lblModifiedValue.Text = "-";
            // 
            // lblEditingValue
            // 
            this.lblEditingValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEditingValue.Location = new System.Drawing.Point(340, 145);
            this.lblEditingValue.Name = "lblEditingValue";
            this.lblEditingValue.Size = new System.Drawing.Size(180, 53);
            this.lblEditingValue.TabIndex = 6;
            this.lblEditingValue.Text = "-";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(21F, 46F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 504);
            this.Controls.Add(this.lblEditingValue);
            this.Controls.Add(this.labelEditing);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblModifiedValue);
            this.Controls.Add(this.txtOriginalValue);
            this.Controls.Add(this.labelModified);
            this.Controls.Add(this.labelOriginal);
            this.Font = new System.Drawing.Font("Microsoft JhengHei UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblModifiedValue;
        private System.Windows.Forms.Label lblEditingValue;
    }
}

