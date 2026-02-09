namespace ProductMaintenance;

partial class frmAddModify
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        label4 = new Label();
        txtOnHand = new TextBox();
        label3 = new Label();
        txtUnitPrice = new TextBox();
        label2 = new Label();
        txtDescription = new TextBox();
        label1 = new Label();
        txtProductCode = new TextBox();
        btnCancel = new Button();
        btnAccept = new Button();
        SuspendLayout();
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new Point(25, 125);
        label4.Margin = new Padding(2, 0, 2, 0);
        label4.Name = "label4";
        label4.Size = new Size(58, 15);
        label4.TabIndex = 16;
        label4.Text = "On Hand:";
        // 
        // txtOnHand
        // 
        txtOnHand.Location = new Point(129, 124);
        txtOnHand.Margin = new Padding(2);
        txtOnHand.Name = "txtOnHand";
        txtOnHand.Size = new Size(140, 23);
        txtOnHand.TabIndex = 17;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(25, 91);
        label3.Margin = new Padding(2, 0, 2, 0);
        label3.Name = "label3";
        label3.Size = new Size(61, 15);
        label3.TabIndex = 14;
        label3.Text = "Unit Price:";
        // 
        // txtUnitPrice
        // 
        txtUnitPrice.Location = new Point(129, 89);
        txtUnitPrice.Margin = new Padding(2);
        txtUnitPrice.Name = "txtUnitPrice";
        txtUnitPrice.Size = new Size(140, 23);
        txtUnitPrice.TabIndex = 15;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(25, 56);
        label2.Margin = new Padding(2, 0, 2, 0);
        label2.Name = "label2";
        label2.Size = new Size(70, 15);
        label2.TabIndex = 12;
        label2.Text = "Description:";
        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(129, 54);
        txtDescription.Margin = new Padding(2);
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(311, 23);
        txtDescription.TabIndex = 13;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new Point(25, 21);
        label1.Margin = new Padding(2, 0, 2, 0);
        label1.Name = "label1";
        label1.Size = new Size(83, 15);
        label1.TabIndex = 9;
        label1.Text = "Product Code:";
        // 
        // txtProductCode
        // 
        txtProductCode.Location = new Point(129, 19);
        txtProductCode.Margin = new Padding(2);
        txtProductCode.Name = "txtProductCode";
        txtProductCode.Size = new Size(140, 23);
        txtProductCode.TabIndex = 10;
        txtProductCode.TextChanged += txtProductCode_TextChanged;
        // 
        // btnCancel
        // 
        btnCancel.Location = new Point(237, 163);
        btnCancel.Margin = new Padding(2);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(90, 24);
        btnCancel.TabIndex = 19;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        btnCancel.Click += btnCancel_Click;
        // 
        // btnAccept
        // 
        btnAccept.Location = new Point(129, 163);
        btnAccept.Margin = new Padding(2);
        btnAccept.Name = "btnAccept";
        btnAccept.Size = new Size(90, 24);
        btnAccept.TabIndex = 18;
        btnAccept.Text = "Accept";
        btnAccept.UseVisualStyleBackColor = true;
        btnAccept.Click += btnAccept_Click;
        // 
        // frmAddModify
        // 
        AcceptButton = btnAccept;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(466, 207);
        ControlBox = false;
        Controls.Add(btnCancel);
        Controls.Add(btnAccept);
        Controls.Add(label4);
        Controls.Add(txtOnHand);
        Controls.Add(label3);
        Controls.Add(txtUnitPrice);
        Controls.Add(label2);
        Controls.Add(txtDescription);
        Controls.Add(label1);
        Controls.Add(txtProductCode);
        Margin = new Padding(2);
        MaximizeBox = false;
        Name = "frmAddModify";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Add / Modify";
        Load += frmAddModify_Load;
        ResumeLayout(false);
        PerformLayout();

    }

    #endregion

    private Label label4;
    private TextBox txtOnHand;
    private Label label3;
    private TextBox txtUnitPrice;
    private Label label2;
    private TextBox txtDescription;
    private Label label1;
    private TextBox txtProductCode;
    private Button btnCancel;
    private Button btnAccept;
}