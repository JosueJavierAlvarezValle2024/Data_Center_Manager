namespace Ejercicio_4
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
            groupBox1 = new GroupBox();
            btnGuardarLog = new Button();
            txtUsuarioLog = new TextBox();
            groupBox2 = new GroupBox();
            lblServer = new Label();
            btnBuscarServer = new Button();
            btnGuardarServer = new Button();
            txtOS = new TextBox();
            txtIDServer = new TextBox();
            groupBox3 = new GroupBox();
            lblRack = new Label();
            btnVerSlot = new Button();
            btnActualizarSlot = new Button();
            txtEstadoSlot = new TextBox();
            txtSlot = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnGuardarLog);
            groupBox1.Controls.Add(txtUsuarioLog);
            groupBox1.Location = new Point(71, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(270, 261);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bitacora";
            // 
            // btnGuardarLog
            // 
            btnGuardarLog.Location = new Point(53, 140);
            btnGuardarLog.Name = "btnGuardarLog";
            btnGuardarLog.Size = new Size(148, 29);
            btnGuardarLog.TabIndex = 1;
            btnGuardarLog.Text = "Registrar Acceso";
            btnGuardarLog.UseVisualStyleBackColor = true;
            btnGuardarLog.Click += btnGuardarLog_Click;
            // 
            // txtUsuarioLog
            // 
            txtUsuarioLog.Location = new Point(33, 71);
            txtUsuarioLog.Name = "txtUsuarioLog";
            txtUsuarioLog.Size = new Size(194, 27);
            txtUsuarioLog.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblServer);
            groupBox2.Controls.Add(btnBuscarServer);
            groupBox2.Controls.Add(btnGuardarServer);
            groupBox2.Controls.Add(txtOS);
            groupBox2.Controls.Add(txtIDServer);
            groupBox2.Location = new Point(412, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(539, 306);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Inventario";
            // 
            // lblServer
            // 
            lblServer.AutoSize = true;
            lblServer.Location = new Point(260, 212);
            lblServer.Name = "lblServer";
            lblServer.Size = new Size(27, 20);
            lblServer.TabIndex = 4;
            lblServer.Text = "---";
            // 
            // btnBuscarServer
            // 
            btnBuscarServer.Location = new Point(353, 94);
            btnBuscarServer.Name = "btnBuscarServer";
            btnBuscarServer.Size = new Size(138, 29);
            btnBuscarServer.TabIndex = 3;
            btnBuscarServer.Text = "Buscar Server";
            btnBuscarServer.UseVisualStyleBackColor = true;
            btnBuscarServer.Click += btnBuscarServer_Click;
            // 
            // btnGuardarServer
            // 
            btnGuardarServer.Location = new Point(353, 47);
            btnGuardarServer.Name = "btnGuardarServer";
            btnGuardarServer.Size = new Size(138, 29);
            btnGuardarServer.TabIndex = 2;
            btnGuardarServer.Text = "Guardar Server";
            btnGuardarServer.UseVisualStyleBackColor = true;
            btnGuardarServer.Click += btnGuardarServer_Click;
            // 
            // txtOS
            // 
            txtOS.Location = new Point(71, 95);
            txtOS.Name = "txtOS";
            txtOS.Size = new Size(125, 27);
            txtOS.TabIndex = 1;
            // 
            // txtIDServer
            // 
            txtIDServer.Location = new Point(71, 47);
            txtIDServer.Name = "txtIDServer";
            txtIDServer.Size = new Size(125, 27);
            txtIDServer.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblRack);
            groupBox3.Controls.Add(btnVerSlot);
            groupBox3.Controls.Add(btnActualizarSlot);
            groupBox3.Controls.Add(txtEstadoSlot);
            groupBox3.Controls.Add(txtSlot);
            groupBox3.Location = new Point(31, 347);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(969, 262);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Estado del Rack";
            // 
            // lblRack
            // 
            lblRack.AutoSize = true;
            lblRack.Location = new Point(402, 214);
            lblRack.Name = "lblRack";
            lblRack.Size = new Size(27, 20);
            lblRack.TabIndex = 4;
            lblRack.Text = "---";
            // 
            // btnVerSlot
            // 
            btnVerSlot.Location = new Point(537, 134);
            btnVerSlot.Name = "btnVerSlot";
            btnVerSlot.Size = new Size(94, 29);
            btnVerSlot.TabIndex = 3;
            btnVerSlot.Text = "Ver Slot";
            btnVerSlot.UseVisualStyleBackColor = true;
            btnVerSlot.Click += btnVerSlot_Click;
            // 
            // btnActualizarSlot
            // 
            btnActualizarSlot.Location = new Point(537, 61);
            btnActualizarSlot.Name = "btnActualizarSlot";
            btnActualizarSlot.Size = new Size(131, 29);
            btnActualizarSlot.TabIndex = 2;
            btnActualizarSlot.Text = "Actualizar Slot";
            btnActualizarSlot.UseVisualStyleBackColor = true;
            btnActualizarSlot.Click += btnActualizarSlot_Click;
            // 
            // txtEstadoSlot
            // 
            txtEstadoSlot.Location = new Point(108, 120);
            txtEstadoSlot.Name = "txtEstadoSlot";
            txtEstadoSlot.Size = new Size(125, 27);
            txtEstadoSlot.TabIndex = 1;
            // 
            // txtSlot
            // 
            txtSlot.Location = new Point(108, 64);
            txtSlot.Name = "txtSlot";
            txtSlot.Size = new Size(125, 27);
            txtSlot.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Aqua;
            ClientSize = new Size(1061, 633);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnGuardarLog;
        private TextBox txtUsuarioLog;
        private GroupBox groupBox2;
        private Label lblServer;
        private Button btnBuscarServer;
        private Button btnGuardarServer;
        private TextBox txtOS;
        private TextBox txtIDServer;
        private GroupBox groupBox3;
        private Button btnActualizarSlot;
        private TextBox txtEstadoSlot;
        private TextBox txtSlot;
        private Button btnVerSlot;
        private Label lblRack;
    }
}
