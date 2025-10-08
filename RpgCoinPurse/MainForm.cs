using System;
using System.Drawing;
using System.Windows.Forms;
using RpgLib;

namespace RpgCoinPurse
{
    public partial class MainForm : Form
    {
        private RpgMoney currentMoney;
        
        // UI Controls
        private Label lblTitle;
        private GroupBox grpCoinCounts;
        private Label lblPP;
        private Label lblGP;
        private Label lblSP;
        private Label lblCP;
        private Label lblPPValue;
        private Label lblGPValue;
        private Label lblSPValue;
        private Label lblCPValue;
        
        private GroupBox grpAddCoins;
        private Label lblAddPP;
        private Label lblAddGP;
        private Label lblAddSP;
        private Label lblAddCP;
        private NumericUpDown numAddPP;
        private NumericUpDown numAddGP;
        private NumericUpDown numAddSP;
        private NumericUpDown numAddCP;
        private Button btnAdd;
        
        private GroupBox grpRemoveCoins;
        private Label lblRemovePP;
        private Label lblRemoveGP;
        private Label lblRemoveSP;
        private Label lblRemoveCP;
        private NumericUpDown numRemovePP;
        private NumericUpDown numRemoveGP;
        private NumericUpDown numRemoveSP;
        private NumericUpDown numRemoveCP;
        private Button btnRemove;
        
        private GroupBox grpActions;
        private CheckBox chkAutoBalance;
        private Button btnClear;
        
        private GroupBox grpInfo;
        private Label lblTotalValueLabel;
        private Label lblTotalValue;

        public MainForm()
        {
            InitializeComponent();
            currentMoney = RpgMoney.Zero;
            UpdateDisplay();
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpCoinCounts = new System.Windows.Forms.GroupBox();
            this.lblPP = new System.Windows.Forms.Label();
            this.lblPPValue = new System.Windows.Forms.Label();
            this.lblGP = new System.Windows.Forms.Label();
            this.lblGPValue = new System.Windows.Forms.Label();
            this.lblSP = new System.Windows.Forms.Label();
            this.lblSPValue = new System.Windows.Forms.Label();
            this.lblCP = new System.Windows.Forms.Label();
            this.lblCPValue = new System.Windows.Forms.Label();
            this.grpAddCoins = new System.Windows.Forms.GroupBox();
            this.lblAddPP = new System.Windows.Forms.Label();
            this.numAddPP = new System.Windows.Forms.NumericUpDown();
            this.lblAddGP = new System.Windows.Forms.Label();
            this.numAddGP = new System.Windows.Forms.NumericUpDown();
            this.lblAddSP = new System.Windows.Forms.Label();
            this.numAddSP = new System.Windows.Forms.NumericUpDown();
            this.lblAddCP = new System.Windows.Forms.Label();
            this.numAddCP = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpRemoveCoins = new System.Windows.Forms.GroupBox();
            this.lblRemovePP = new System.Windows.Forms.Label();
            this.numRemovePP = new System.Windows.Forms.NumericUpDown();
            this.lblRemoveGP = new System.Windows.Forms.Label();
            this.numRemoveGP = new System.Windows.Forms.NumericUpDown();
            this.lblRemoveSP = new System.Windows.Forms.Label();
            this.numRemoveSP = new System.Windows.Forms.NumericUpDown();
            this.lblRemoveCP = new System.Windows.Forms.Label();
            this.numRemoveCP = new System.Windows.Forms.NumericUpDown();
            this.btnRemove = new System.Windows.Forms.Button();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.chkAutoBalance = new System.Windows.Forms.CheckBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.lblTotalValueLabel = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.grpCoinCounts.SuspendLayout();
            this.grpAddCoins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAddPP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddGP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddCP)).BeginInit();
            this.grpRemoveCoins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRemovePP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRemoveGP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRemoveSP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRemoveCP)).BeginInit();
            this.grpActions.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "RPG Coin Purse";
            // 
            // grpCoinCounts
            // 
            this.grpCoinCounts.Controls.Add(this.lblPP);
            this.grpCoinCounts.Controls.Add(this.lblPPValue);
            this.grpCoinCounts.Controls.Add(this.lblGP);
            this.grpCoinCounts.Controls.Add(this.lblGPValue);
            this.grpCoinCounts.Controls.Add(this.lblSP);
            this.grpCoinCounts.Controls.Add(this.lblSPValue);
            this.grpCoinCounts.Controls.Add(this.lblCP);
            this.grpCoinCounts.Controls.Add(this.lblCPValue);
            this.grpCoinCounts.Location = new System.Drawing.Point(20, 50);
            this.grpCoinCounts.Name = "grpCoinCounts";
            this.grpCoinCounts.Size = new System.Drawing.Size(250, 150);
            this.grpCoinCounts.TabIndex = 1;
            this.grpCoinCounts.TabStop = false;
            this.grpCoinCounts.Text = "Current Coin Counts";
            // 
            // lblPP
            // 
            this.lblPP.Location = new System.Drawing.Point(20, 25);
            this.lblPP.Name = "lblPP";
            this.lblPP.Size = new System.Drawing.Size(120, 20);
            this.lblPP.TabIndex = 0;
            this.lblPP.Text = "Platinum (PP):";
            // 
            // lblPPValue
            // 
            this.lblPPValue.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblPPValue.Location = new System.Drawing.Point(150, 25);
            this.lblPPValue.Name = "lblPPValue";
            this.lblPPValue.Size = new System.Drawing.Size(80, 20);
            this.lblPPValue.TabIndex = 1;
            this.lblPPValue.Text = "0";
            // 
            // lblGP
            // 
            this.lblGP.Location = new System.Drawing.Point(20, 55);
            this.lblGP.Name = "lblGP";
            this.lblGP.Size = new System.Drawing.Size(120, 20);
            this.lblGP.TabIndex = 2;
            this.lblGP.Text = "Gold (GP):";
            // 
            // lblGPValue
            // 
            this.lblGPValue.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblGPValue.Location = new System.Drawing.Point(150, 55);
            this.lblGPValue.Name = "lblGPValue";
            this.lblGPValue.Size = new System.Drawing.Size(80, 20);
            this.lblGPValue.TabIndex = 3;
            this.lblGPValue.Text = "0";
            // 
            // lblSP
            // 
            this.lblSP.Location = new System.Drawing.Point(20, 85);
            this.lblSP.Name = "lblSP";
            this.lblSP.Size = new System.Drawing.Size(120, 20);
            this.lblSP.TabIndex = 4;
            this.lblSP.Text = "Silver (SP):";
            // 
            // lblSPValue
            // 
            this.lblSPValue.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblSPValue.Location = new System.Drawing.Point(150, 85);
            this.lblSPValue.Name = "lblSPValue";
            this.lblSPValue.Size = new System.Drawing.Size(80, 20);
            this.lblSPValue.TabIndex = 5;
            this.lblSPValue.Text = "0";
            // 
            // lblCP
            // 
            this.lblCP.Location = new System.Drawing.Point(20, 115);
            this.lblCP.Name = "lblCP";
            this.lblCP.Size = new System.Drawing.Size(120, 20);
            this.lblCP.TabIndex = 6;
            this.lblCP.Text = "Copper (CP):";
            // 
            // lblCPValue
            // 
            this.lblCPValue.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblCPValue.Location = new System.Drawing.Point(150, 115);
            this.lblCPValue.Name = "lblCPValue";
            this.lblCPValue.Size = new System.Drawing.Size(80, 20);
            this.lblCPValue.TabIndex = 7;
            this.lblCPValue.Text = "0";
            // 
            // grpAddCoins
            // 
            this.grpAddCoins.Controls.Add(this.lblAddPP);
            this.grpAddCoins.Controls.Add(this.numAddPP);
            this.grpAddCoins.Controls.Add(this.lblAddGP);
            this.grpAddCoins.Controls.Add(this.numAddGP);
            this.grpAddCoins.Controls.Add(this.lblAddSP);
            this.grpAddCoins.Controls.Add(this.numAddSP);
            this.grpAddCoins.Controls.Add(this.lblAddCP);
            this.grpAddCoins.Controls.Add(this.numAddCP);
            this.grpAddCoins.Controls.Add(this.btnAdd);
            this.grpAddCoins.Location = new System.Drawing.Point(290, 50);
            this.grpAddCoins.Name = "grpAddCoins";
            this.grpAddCoins.Size = new System.Drawing.Size(280, 180);
            this.grpAddCoins.TabIndex = 2;
            this.grpAddCoins.TabStop = false;
            this.grpAddCoins.Text = "Add Coins";
            // 
            // lblAddPP
            // 
            this.lblAddPP.Location = new System.Drawing.Point(20, 25);
            this.lblAddPP.Name = "lblAddPP";
            this.lblAddPP.Size = new System.Drawing.Size(120, 20);
            this.lblAddPP.TabIndex = 0;
            this.lblAddPP.Text = "Platinum:";
            // 
            // numAddPP
            // 
            this.numAddPP.Location = new System.Drawing.Point(150, 25);
            this.numAddPP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numAddPP.Name = "numAddPP";
            this.numAddPP.Size = new System.Drawing.Size(100, 26);
            this.numAddPP.TabIndex = 1;
            // 
            // lblAddGP
            // 
            this.lblAddGP.Location = new System.Drawing.Point(20, 55);
            this.lblAddGP.Name = "lblAddGP";
            this.lblAddGP.Size = new System.Drawing.Size(120, 20);
            this.lblAddGP.TabIndex = 2;
            this.lblAddGP.Text = "Gold:";
            // 
            // numAddGP
            // 
            this.numAddGP.Location = new System.Drawing.Point(150, 55);
            this.numAddGP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numAddGP.Name = "numAddGP";
            this.numAddGP.Size = new System.Drawing.Size(100, 26);
            this.numAddGP.TabIndex = 3;
            // 
            // lblAddSP
            // 
            this.lblAddSP.Location = new System.Drawing.Point(20, 85);
            this.lblAddSP.Name = "lblAddSP";
            this.lblAddSP.Size = new System.Drawing.Size(120, 20);
            this.lblAddSP.TabIndex = 4;
            this.lblAddSP.Text = "Silver:";
            // 
            // numAddSP
            // 
            this.numAddSP.Location = new System.Drawing.Point(150, 85);
            this.numAddSP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numAddSP.Name = "numAddSP";
            this.numAddSP.Size = new System.Drawing.Size(100, 26);
            this.numAddSP.TabIndex = 5;
            // 
            // lblAddCP
            // 
            this.lblAddCP.Location = new System.Drawing.Point(20, 115);
            this.lblAddCP.Name = "lblAddCP";
            this.lblAddCP.Size = new System.Drawing.Size(120, 20);
            this.lblAddCP.TabIndex = 6;
            this.lblAddCP.Text = "Copper:";
            // 
            // numAddCP
            // 
            this.numAddCP.Location = new System.Drawing.Point(150, 115);
            this.numAddCP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numAddCP.Name = "numAddCP";
            this.numAddCP.Size = new System.Drawing.Size(100, 26);
            this.numAddCP.TabIndex = 7;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(150, 145);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 25);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.BtnAdd_Click);
            // 
            // grpRemoveCoins
            // 
            this.grpRemoveCoins.Controls.Add(this.lblRemovePP);
            this.grpRemoveCoins.Controls.Add(this.numRemovePP);
            this.grpRemoveCoins.Controls.Add(this.lblRemoveGP);
            this.grpRemoveCoins.Controls.Add(this.numRemoveGP);
            this.grpRemoveCoins.Controls.Add(this.lblRemoveSP);
            this.grpRemoveCoins.Controls.Add(this.numRemoveSP);
            this.grpRemoveCoins.Controls.Add(this.lblRemoveCP);
            this.grpRemoveCoins.Controls.Add(this.numRemoveCP);
            this.grpRemoveCoins.Controls.Add(this.btnRemove);
            this.grpRemoveCoins.Location = new System.Drawing.Point(20, 240);
            this.grpRemoveCoins.Name = "grpRemoveCoins";
            this.grpRemoveCoins.Size = new System.Drawing.Size(280, 180);
            this.grpRemoveCoins.TabIndex = 3;
            this.grpRemoveCoins.TabStop = false;
            this.grpRemoveCoins.Text = "Remove Coins";
            // 
            // lblRemovePP
            // 
            this.lblRemovePP.Location = new System.Drawing.Point(20, 25);
            this.lblRemovePP.Name = "lblRemovePP";
            this.lblRemovePP.Size = new System.Drawing.Size(120, 20);
            this.lblRemovePP.TabIndex = 0;
            this.lblRemovePP.Text = "Platinum:";
            // 
            // numRemovePP
            // 
            this.numRemovePP.Location = new System.Drawing.Point(150, 25);
            this.numRemovePP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numRemovePP.Name = "numRemovePP";
            this.numRemovePP.Size = new System.Drawing.Size(100, 26);
            this.numRemovePP.TabIndex = 1;
            // 
            // lblRemoveGP
            // 
            this.lblRemoveGP.Location = new System.Drawing.Point(20, 55);
            this.lblRemoveGP.Name = "lblRemoveGP";
            this.lblRemoveGP.Size = new System.Drawing.Size(120, 20);
            this.lblRemoveGP.TabIndex = 2;
            this.lblRemoveGP.Text = "Gold:";
            // 
            // numRemoveGP
            // 
            this.numRemoveGP.Location = new System.Drawing.Point(150, 55);
            this.numRemoveGP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numRemoveGP.Name = "numRemoveGP";
            this.numRemoveGP.Size = new System.Drawing.Size(100, 26);
            this.numRemoveGP.TabIndex = 3;
            // 
            // lblRemoveSP
            // 
            this.lblRemoveSP.Location = new System.Drawing.Point(20, 85);
            this.lblRemoveSP.Name = "lblRemoveSP";
            this.lblRemoveSP.Size = new System.Drawing.Size(120, 20);
            this.lblRemoveSP.TabIndex = 4;
            this.lblRemoveSP.Text = "Silver:";
            // 
            // numRemoveSP
            // 
            this.numRemoveSP.Location = new System.Drawing.Point(150, 85);
            this.numRemoveSP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numRemoveSP.Name = "numRemoveSP";
            this.numRemoveSP.Size = new System.Drawing.Size(100, 26);
            this.numRemoveSP.TabIndex = 5;
            // 
            // lblRemoveCP
            // 
            this.lblRemoveCP.Location = new System.Drawing.Point(20, 115);
            this.lblRemoveCP.Name = "lblRemoveCP";
            this.lblRemoveCP.Size = new System.Drawing.Size(120, 20);
            this.lblRemoveCP.TabIndex = 6;
            this.lblRemoveCP.Text = "Copper:";
            // 
            // numRemoveCP
            // 
            this.numRemoveCP.Location = new System.Drawing.Point(150, 115);
            this.numRemoveCP.Maximum = new decimal(new int[] {
            2147483647,
            0,
            0,
            0});
            this.numRemoveCP.Name = "numRemoveCP";
            this.numRemoveCP.Size = new System.Drawing.Size(100, 26);
            this.numRemoveCP.TabIndex = 7;
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(150, 145);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(100, 25);
            this.btnRemove.TabIndex = 8;
            this.btnRemove.Text = "Remove";
            this.btnRemove.Click += new System.EventHandler(this.BtnRemove_Click);
            // 
            // grpActions
            // 
            this.grpActions.Controls.Add(this.chkAutoBalance);
            this.grpActions.Controls.Add(this.btnClear);
            this.grpActions.Location = new System.Drawing.Point(320, 240);
            this.grpActions.Name = "grpActions";
            this.grpActions.Size = new System.Drawing.Size(250, 110);
            this.grpActions.TabIndex = 4;
            this.grpActions.TabStop = false;
            this.grpActions.Text = "Actions";
            // 
            // chkAutoBalance
            // 
            this.chkAutoBalance.Location = new System.Drawing.Point(10, 25);
            this.chkAutoBalance.Name = "chkAutoBalance";
            this.chkAutoBalance.Size = new System.Drawing.Size(230, 30);
            this.chkAutoBalance.TabIndex = 0;
            this.chkAutoBalance.Text = "Auto-Balance";
            this.chkAutoBalance.CheckedChanged += new System.EventHandler(this.ChkAutoBalance_CheckedChanged);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(10, 65);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(230, 30);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // grpInfo
            // 
            this.grpInfo.Controls.Add(this.lblTotalValueLabel);
            this.grpInfo.Controls.Add(this.lblTotalValue);
            this.grpInfo.Location = new System.Drawing.Point(320, 360);
            this.grpInfo.Name = "grpInfo";
            this.grpInfo.Size = new System.Drawing.Size(250, 60);
            this.grpInfo.TabIndex = 5;
            this.grpInfo.TabStop = false;
            this.grpInfo.Text = "Information";
            // 
            // lblTotalValueLabel
            // 
            this.lblTotalValueLabel.Location = new System.Drawing.Point(20, 25);
            this.lblTotalValueLabel.Name = "lblTotalValueLabel";
            this.lblTotalValueLabel.Size = new System.Drawing.Size(80, 20);
            this.lblTotalValueLabel.TabIndex = 0;
            this.lblTotalValueLabel.Text = "Total Value:";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.Location = new System.Drawing.Point(105, 25);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(130, 20);
            this.lblTotalValue.TabIndex = 1;
            this.lblTotalValue.Text = "0 cp";
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(578, 444);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpCoinCounts);
            this.Controls.Add(this.grpAddCoins);
            this.Controls.Add(this.grpRemoveCoins);
            this.Controls.Add(this.grpActions);
            this.Controls.Add(this.grpInfo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RPG Coin Purse";
            this.grpCoinCounts.ResumeLayout(false);
            this.grpAddCoins.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numAddPP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddGP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAddCP)).EndInit();
            this.grpRemoveCoins.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numRemovePP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRemoveGP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRemoveSP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRemoveCP)).EndInit();
            this.grpActions.ResumeLayout(false);
            this.grpInfo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int pp = (int)numAddPP.Value;
                int gp = (int)numAddGP.Value;
                int sp = (int)numAddSP.Value;
                int cp = (int)numAddCP.Value;

                if (pp == 0 && gp == 0 && sp == 0 && cp == 0)
                {
                    MessageBox.Show("Please enter at least one coin to add.", "No Coins", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                RpgMoney toAdd = new RpgMoney(pp, gp, sp, cp);
                currentMoney = currentMoney.Add(toAdd);

                // Reset input fields
                numAddPP.Value = 0;
                numAddGP.Value = 0;
                numAddSP.Value = 0;
                numAddCP.Value = 0;

                UpdateDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding coins: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                int pp = (int)numRemovePP.Value;
                int gp = (int)numRemoveGP.Value;
                int sp = (int)numRemoveSP.Value;
                int cp = (int)numRemoveCP.Value;

                if (pp == 0 && gp == 0 && sp == 0 && cp == 0)
                {
                    MessageBox.Show("Please enter at least one coin to remove.", "No Coins", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                RpgMoney toRemove = new RpgMoney(pp, gp, sp, cp);
                RpgMoney result;
                
                if (currentMoney.TrySubtract(toRemove, out result))
                {
                    currentMoney = result;

                    // Reset input fields
                    numRemovePP.Value = 0;
                    numRemoveGP.Value = 0;
                    numRemoveSP.Value = 0;
                    numRemoveCP.Value = 0;

                    UpdateDisplay();
                }
                else
                {
                    MessageBox.Show("Insufficient coins to remove the specified amount.", "Insufficient Funds", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing coins: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChkAutoBalance_CheckedChanged(object sender, EventArgs e)
        {
            // Recreate the RpgMoney with the new auto-balance setting
            currentMoney = new RpgMoney(
                currentMoney.PP.Value,
                currentMoney.GP.Value,
                currentMoney.SP.Value,
                currentMoney.CP.Value,
                chkAutoBalance.Checked);
            
            UpdateDisplay();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to clear all coins?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                currentMoney = RpgMoney.Zero;
                UpdateDisplay();
            }
        }

        private void UpdateDisplay()
        {
            lblPPValue.Text = currentMoney.PP.Value.ToString();
            lblGPValue.Text = currentMoney.GP.Value.ToString();
            lblSPValue.Text = currentMoney.SP.Value.ToString();
            lblCPValue.Text = currentMoney.CP.Value.ToString();
            
            int totalCP = currentMoney.GetTotalValueInCP();
            lblTotalValue.Text = totalCP.ToString() + " cp";
        }
    }
}
