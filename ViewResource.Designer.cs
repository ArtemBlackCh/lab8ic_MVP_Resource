namespace MVP_Resource
{
    partial class ViewResource
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBenefits = new Label();
            txtBenefits = new TextBox();
            lblCost = new Label();
            txtCost = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            SuspendLayout();
            lblBenefits.AutoSize = true;
            lblBenefits.Location = new Point(20, 25);
            lblBenefits.Name = "lblBenefits";
            lblBenefits.Size = new Size(120, 15);
            lblBenefits.TabIndex = 0;
            lblBenefits.Text = "Вигоди від ресурсу:";
            txtBenefits.Location = new Point(230, 22);
            txtBenefits.Name = "txtBenefits";
            txtBenefits.Size = new Size(170, 23);
            txtBenefits.TabIndex = 1;
            lblCost.AutoSize = true;
            lblCost.Location = new Point(20, 65);
            lblCost.Name = "lblCost";
            lblCost.Size = new Size(160, 15);
            lblCost.TabIndex = 2;
            lblCost.Text = "Загальні витрати на ресурс:";
            txtCost.Location = new Point(230, 62);
            txtCost.Name = "txtCost";
            txtCost.Size = new Size(170, 23);
            txtCost.TabIndex = 3;
            btnCalculate.Location = new Point(20, 105);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(380, 34);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Розрахувати";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblResult.Location = new Point(20, 160);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(0, 20);
            lblResult.TabIndex = 5;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 211);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtCost);
            Controls.Add(lblCost);
            Controls.Add(txtBenefits);
            Controls.Add(lblBenefits);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ViewResource";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MVP: коефіцієнт ефективності ресурсів";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBenefits;
        private TextBox txtBenefits;
        private Label lblCost;
        private TextBox txtCost;
        private Button btnCalculate;
        private Label lblResult;
    }
}
