namespace DEJOS_MIDTERM_LABEXAM1
{
    partial class Form1
    {
       
        private System.ComponentModel.IContainer components = null;

        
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
        // Designer fields
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;

        private System.Windows.Forms.ToolStripMenuItem posCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posIncToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posOrderingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem simplePOSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem posAdministratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posAdminIncToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posAdminOrderingToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem userAccountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountPageToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem payrollToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeInfoToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userReportsToolStripMenuItem;

        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.posCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posIncToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posOrderingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simplePOSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posAdministratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posAdminIncToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posAdminOrderingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.posCashierToolStripMenuItem,
            this.posAdministratorToolStripMenuItem,
            this.userAccountToolStripMenuItem,
            this.payrollToolStripMenuItem,
            this.employeeInfoToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.windowToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // posCashierToolStripMenuItem
            // 
            this.posCashierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.posIncToolStripMenuItem,
            this.posOrderingToolStripMenuItem,
            this.simplePOSToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.posCashierToolStripMenuItem.Name = "posCashierToolStripMenuItem";
            this.posCashierToolStripMenuItem.Size = new System.Drawing.Size(102, 24);
            this.posCashierToolStripMenuItem.Text = "POS Cashier";
            // 
            // posIncToolStripMenuItem
            // 
            this.posIncToolStripMenuItem.Name = "posIncToolStripMenuItem";
            this.posIncToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.posIncToolStripMenuItem.Text = "4Jee POS Inc.";
            this.posIncToolStripMenuItem.Click += new System.EventHandler(this.PosInc_Click);
            // 
            // posOrderingToolStripMenuItem
            // 
            this.posOrderingToolStripMenuItem.Name = "posOrderingToolStripMenuItem";
            this.posOrderingToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.posOrderingToolStripMenuItem.Text = "4Jee POS Ordering";
            this.posOrderingToolStripMenuItem.Click += new System.EventHandler(this.PosOrdering_Click);
            // 
            // simplePOSToolStripMenuItem
            // 
            this.simplePOSToolStripMenuItem.Name = "simplePOSToolStripMenuItem";
            this.simplePOSToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.simplePOSToolStripMenuItem.Text = "Simple POS";
            this.simplePOSToolStripMenuItem.Click += new System.EventHandler(this.SimplePOS_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.Logout_Click);
            // 
            // posAdministratorToolStripMenuItem
            // 
            this.posAdministratorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.posAdminIncToolStripMenuItem,
            this.posAdminOrderingToolStripMenuItem});
            this.posAdministratorToolStripMenuItem.Name = "posAdministratorToolStripMenuItem";
            this.posAdministratorToolStripMenuItem.Size = new System.Drawing.Size(145, 24);
            this.posAdministratorToolStripMenuItem.Text = "POS Administrator";
            // 
            // posAdminIncToolStripMenuItem
            // 
            this.posAdminIncToolStripMenuItem.Name = "posAdminIncToolStripMenuItem";
            this.posAdminIncToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.posAdminIncToolStripMenuItem.Text = "4Jee POS Inc.";
            this.posAdminIncToolStripMenuItem.Click += new System.EventHandler(this.PosInc_Click);
            // 
            // posAdminOrderingToolStripMenuItem
            // 
            this.posAdminOrderingToolStripMenuItem.Name = "posAdminOrderingToolStripMenuItem";
            this.posAdminOrderingToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.posAdminOrderingToolStripMenuItem.Text = "4Jee POS Ordering";
            this.posAdminOrderingToolStripMenuItem.Click += new System.EventHandler(this.PosOrdering_Click);
            // 
            // userAccountToolStripMenuItem
            // 
            this.userAccountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.userAccountPageToolStripMenuItem});
            this.userAccountToolStripMenuItem.Name = "userAccountToolStripMenuItem";
            this.userAccountToolStripMenuItem.Size = new System.Drawing.Size(110, 24);
            this.userAccountToolStripMenuItem.Text = "User Account";
            // 
            // userAccountPageToolStripMenuItem
            // 
            this.userAccountPageToolStripMenuItem.Name = "userAccountPageToolStripMenuItem";
            this.userAccountPageToolStripMenuItem.Size = new System.Drawing.Size(215, 26);
            this.userAccountPageToolStripMenuItem.Text = "User Account Page";
            this.userAccountPageToolStripMenuItem.Click += new System.EventHandler(this.UserAccountPage_Click);
            // 
            // payrollToolStripMenuItem
            // 
            this.payrollToolStripMenuItem.Name = "payrollToolStripMenuItem";
            this.payrollToolStripMenuItem.Size = new System.Drawing.Size(67, 24);
            this.payrollToolStripMenuItem.Text = "Payroll";
            this.payrollToolStripMenuItem.Click += new System.EventHandler(this.Payroll_Click);
            // 
            // employeeInfoToolStripMenuItem
            // 
            this.employeeInfoToolStripMenuItem.Name = "employeeInfoToolStripMenuItem";
            this.employeeInfoToolStripMenuItem.Size = new System.Drawing.Size(171, 24);
            this.employeeInfoToolStripMenuItem.Text = "Employee Information";
            this.employeeInfoToolStripMenuItem.Click += new System.EventHandler(this.EmployeeInfo_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salesReportsToolStripMenuItem,
            this.productReportsToolStripMenuItem,
            this.employeesReportsToolStripMenuItem,
            this.payrollReportsToolStripMenuItem,
            this.userReportsToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.reportsToolStripMenuItem.Text = "Reports";
            // 
            // salesReportsToolStripMenuItem
            // 
            this.salesReportsToolStripMenuItem.Name = "salesReportsToolStripMenuItem";
            this.salesReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.salesReportsToolStripMenuItem.Text = "Sales Reports";
            this.salesReportsToolStripMenuItem.Click += new System.EventHandler(this.SalesReports_Click);
            // 
            // productReportsToolStripMenuItem
            // 
            this.productReportsToolStripMenuItem.Name = "productReportsToolStripMenuItem";
            this.productReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.productReportsToolStripMenuItem.Text = "Product Reports";
            this.productReportsToolStripMenuItem.Click += new System.EventHandler(this.ProductReports_Click);
            // 
            // employeesReportsToolStripMenuItem
            // 
            this.employeesReportsToolStripMenuItem.Name = "employeesReportsToolStripMenuItem";
            this.employeesReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.employeesReportsToolStripMenuItem.Text = "Employees Reports";
            this.employeesReportsToolStripMenuItem.Click += new System.EventHandler(this.EmployeesReports_Click);
            // 
            // payrollReportsToolStripMenuItem
            // 
            this.payrollReportsToolStripMenuItem.Name = "payrollReportsToolStripMenuItem";
            this.payrollReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.payrollReportsToolStripMenuItem.Text = "Payroll Reports";
            this.payrollReportsToolStripMenuItem.Click += new System.EventHandler(this.PayrollReports_Click);
            // 
            // userReportsToolStripMenuItem
            // 
            this.userReportsToolStripMenuItem.Name = "userReportsToolStripMenuItem";
            this.userReportsToolStripMenuItem.Size = new System.Drawing.Size(219, 26);
            this.userReportsToolStripMenuItem.Text = "User Reports";
            this.userReportsToolStripMenuItem.Click += new System.EventHandler(this.UserReports_Click);
            // 
            // windowToolStripMenuItem
            // 
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tileVerticalToolStripMenuItem,
            this.tileHorizontalToolStripMenuItem,
            this.cascadeToolStripMenuItem});
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Size = new System.Drawing.Size(78, 24);
            this.windowToolStripMenuItem.Text = "Window";
            // 
            // tileVerticalToolStripMenuItem
            // 
            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.TileVertical_Click);
            // 
            // tileHorizontalToolStripMenuItem
            // 
            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.TileHorizontal_Click);
            // 
            // cascadeToolStripMenuItem
            // 
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(190, 26);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.Cascade_Click);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripLabel1});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 25);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(0, 22);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "POS Main";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

