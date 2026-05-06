namespace CardDatabase
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnCardList = new System.Windows.Forms.Button();
            this.pnlCardList = new System.Windows.Forms.Panel();
            this.lvCards = new System.Windows.Forms.ListView();
            this.cardName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Set = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Number = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlUpload = new System.Windows.Forms.Panel();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.btnGoToList = new System.Windows.Forms.Button();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnAddCard = new System.Windows.Forms.Button();
            this.btnScan = new System.Windows.Forms.Button();
            this.txtCardNumber = new System.Windows.Forms.TextBox();
            this.txtSets = new System.Windows.Forms.TextBox();
            this.txtType = new System.Windows.Forms.TextBox();
            this.txtHP = new System.Windows.Forms.TextBox();
            this.txtCardName = new System.Windows.Forms.TextBox();
            this.txtSet = new System.Windows.Forms.Label();
            this.lblNumber = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblHp = new System.Windows.Forms.Label();
            this.lblCardName = new System.Windows.Forms.Label();
            this.picCard = new System.Windows.Forms.PictureBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pnlCardList.SuspendLayout();
            this.pnlUpload.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCard)).BeginInit();
            this.SuspendLayout();
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(42, 56);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(578, 167);
            this.btnUpload.TabIndex = 0;
            this.btnUpload.Text = "Upload Card";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnCardList
            // 
            this.btnCardList.Location = new System.Drawing.Point(42, 223);
            this.btnCardList.Name = "btnCardList";
            this.btnCardList.Size = new System.Drawing.Size(578, 167);
            this.btnCardList.TabIndex = 1;
            this.btnCardList.Text = "View Card List";
            this.btnCardList.UseVisualStyleBackColor = true;
            this.btnCardList.Click += new System.EventHandler(this.btnCardList_Click);
            // 
            // pnlCardList
            // 
            this.pnlCardList.Controls.Add(this.lvCards);
            this.pnlCardList.Controls.Add(this.btnBack);
            this.pnlCardList.Location = new System.Drawing.Point(758, 12);
            this.pnlCardList.Name = "pnlCardList";
            this.pnlCardList.Size = new System.Drawing.Size(704, 426);
            this.pnlCardList.TabIndex = 2;
            this.pnlCardList.Visible = false;
            // 
            // lvCards
            // 
            this.lvCards.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cardName,
            this.HP,
            this.Type,
            this.Set,
            this.Number});
            this.lvCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvCards.FullRowSelect = true;
            this.lvCards.GridLines = true;
            this.lvCards.HideSelection = false;
            this.lvCards.Location = new System.Drawing.Point(0, 0);
            this.lvCards.Name = "lvCards";
            this.lvCards.Size = new System.Drawing.Size(704, 426);
            this.lvCards.TabIndex = 0;
            this.lvCards.UseCompatibleStateImageBehavior = false;
            this.lvCards.View = System.Windows.Forms.View.Details;
            // 
            // cardName
            // 
            this.cardName.Text = "Name";
            this.cardName.Width = 120;
            // 
            // HP
            // 
            this.HP.Text = "HP";
            this.HP.Width = 50;
            // 
            // Type
            // 
            this.Type.Text = "Type";
            this.Type.Width = 100;
            // 
            // Set
            // 
            this.Set.Text = "Set";
            this.Set.Width = 120;
            // 
            // Number
            // 
            this.Number.Text = "Number";
            this.Number.Width = 80;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(3, 387);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(149, 36);
            this.btnBack.TabIndex = 11;
            this.btnBack.Text = "back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlUpload
            // 
            this.pnlUpload.Controls.Add(this.pnlInfo);
            this.pnlUpload.Controls.Add(this.picCard);
            this.pnlUpload.Location = new System.Drawing.Point(755, 444);
            this.pnlUpload.Name = "pnlUpload";
            this.pnlUpload.Size = new System.Drawing.Size(707, 426);
            this.pnlUpload.TabIndex = 3;
            this.pnlUpload.Visible = false;
            // 
            // pnlInfo
            // 
            this.pnlInfo.Controls.Add(this.btnGoToList);
            this.pnlInfo.Controls.Add(this.btnRetry);
            this.pnlInfo.Controls.Add(this.btnAddCard);
            this.pnlInfo.Controls.Add(this.btnScan);
            this.pnlInfo.Controls.Add(this.txtCardNumber);
            this.pnlInfo.Controls.Add(this.txtSets);
            this.pnlInfo.Controls.Add(this.txtType);
            this.pnlInfo.Controls.Add(this.txtHP);
            this.pnlInfo.Controls.Add(this.txtCardName);
            this.pnlInfo.Controls.Add(this.txtSet);
            this.pnlInfo.Controls.Add(this.lblNumber);
            this.pnlInfo.Controls.Add(this.lblType);
            this.pnlInfo.Controls.Add(this.lblHp);
            this.pnlInfo.Controls.Add(this.lblCardName);
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfo.Location = new System.Drawing.Point(0, 0);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(364, 426);
            this.pnlInfo.TabIndex = 1;
            // 
            // btnGoToList
            // 
            this.btnGoToList.Location = new System.Drawing.Point(183, 363);
            this.btnGoToList.Name = "btnGoToList";
            this.btnGoToList.Size = new System.Drawing.Size(149, 36);
            this.btnGoToList.TabIndex = 13;
            this.btnGoToList.Text = "View Cards";
            this.btnGoToList.UseVisualStyleBackColor = true;
            this.btnGoToList.Click += new System.EventHandler(this.btnGoToList_Click);
            // 
            // btnRetry
            // 
            this.btnRetry.Location = new System.Drawing.Point(24, 363);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(149, 36);
            this.btnRetry.TabIndex = 12;
            this.btnRetry.Text = "Retry";
            this.btnRetry.UseVisualStyleBackColor = true;
            // 
            // btnAddCard
            // 
            this.btnAddCard.Location = new System.Drawing.Point(183, 321);
            this.btnAddCard.Name = "btnAddCard";
            this.btnAddCard.Size = new System.Drawing.Size(149, 36);
            this.btnAddCard.TabIndex = 11;
            this.btnAddCard.Text = "Add Card";
            this.btnAddCard.UseVisualStyleBackColor = true;
            this.btnAddCard.Click += new System.EventHandler(this.btnAddCard_Click);
            // 
            // btnScan
            // 
            this.btnScan.Location = new System.Drawing.Point(27, 321);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(149, 36);
            this.btnScan.TabIndex = 10;
            this.btnScan.Text = "Upload Image";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.Location = new System.Drawing.Point(183, 156);
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.Size = new System.Drawing.Size(175, 20);
            this.txtCardNumber.TabIndex = 9;
            // 
            // txtSets
            // 
            this.txtSets.Location = new System.Drawing.Point(183, 128);
            this.txtSets.Name = "txtSets";
            this.txtSets.Size = new System.Drawing.Size(175, 20);
            this.txtSets.TabIndex = 8;
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(183, 94);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(175, 20);
            this.txtType.TabIndex = 7;
            // 
            // txtHP
            // 
            this.txtHP.Location = new System.Drawing.Point(183, 65);
            this.txtHP.Name = "txtHP";
            this.txtHP.Size = new System.Drawing.Size(175, 20);
            this.txtHP.TabIndex = 6;
            // 
            // txtCardName
            // 
            this.txtCardName.Location = new System.Drawing.Point(183, 37);
            this.txtCardName.Name = "txtCardName";
            this.txtCardName.Size = new System.Drawing.Size(175, 20);
            this.txtCardName.TabIndex = 5;
            // 
            // txtSet
            // 
            this.txtSet.AutoSize = true;
            this.txtSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSet.Location = new System.Drawing.Point(19, 123);
            this.txtSet.Name = "txtSet";
            this.txtSet.Size = new System.Drawing.Size(44, 25);
            this.txtSet.TabIndex = 4;
            this.txtSet.Text = "Set";
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber.Location = new System.Drawing.Point(19, 151);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(139, 25);
            this.lblNumber.TabIndex = 3;
            this.lblNumber.Text = "Card Number";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(19, 89);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(60, 25);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type";
            // 
            // lblHp
            // 
            this.lblHp.AutoSize = true;
            this.lblHp.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHp.Location = new System.Drawing.Point(19, 60);
            this.lblHp.Name = "lblHp";
            this.lblHp.Size = new System.Drawing.Size(41, 25);
            this.lblHp.TabIndex = 1;
            this.lblHp.Text = "HP";
            // 
            // lblCardName
            // 
            this.lblCardName.AutoSize = true;
            this.lblCardName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardName.Location = new System.Drawing.Point(19, 32);
            this.lblCardName.Name = "lblCardName";
            this.lblCardName.Size = new System.Drawing.Size(68, 25);
            this.lblCardName.TabIndex = 0;
            this.lblCardName.Text = "Name";
            this.lblCardName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // picCard
            // 
            this.picCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.picCard.Location = new System.Drawing.Point(364, 0);
            this.picCard.Name = "picCard";
            this.picCard.Size = new System.Drawing.Size(343, 426);
            this.picCard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCard.TabIndex = 0;
            this.picCard.TabStop = false;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(100, 140);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1708, 1035);
            this.Controls.Add(this.pnlCardList);
            this.Controls.Add(this.pnlUpload);
            this.Controls.Add(this.btnCardList);
            this.Controls.Add(this.btnUpload);
            this.Name = "Form1";
            this.Text = "Form1";
            this.pnlCardList.ResumeLayout(false);
            this.pnlUpload.ResumeLayout(false);
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCard)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Button btnCardList;
        private System.Windows.Forms.Panel pnlCardList;
        private System.Windows.Forms.Panel pnlUpload;
        private System.Windows.Forms.PictureBox picCard;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label txtSet;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblHp;
        private System.Windows.Forms.Label lblCardName;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.TextBox txtSets;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.TextBox txtHP;
        private System.Windows.Forms.TextBox txtCardName;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnAddCard;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.ListView lvCards;
        private System.Windows.Forms.ColumnHeader cardName;
        private System.Windows.Forms.ColumnHeader HP;
        private System.Windows.Forms.ColumnHeader Type;
        private System.Windows.Forms.ColumnHeader Set;
        private System.Windows.Forms.ColumnHeader Number;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnGoToList;
        private System.Windows.Forms.Button btnBack;
    }
}

