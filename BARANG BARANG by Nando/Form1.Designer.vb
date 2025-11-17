<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.NAMA = New System.Windows.Forms.TextBox()
        Me.LV = New System.Windows.Forms.ListView()
        Me.KODE = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.HARGA = New System.Windows.Forms.TextBox()
        Me.JUMLAH = New System.Windows.Forms.TextBox()
        Me.TOTAL = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TERIMAKASIH = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.bADD = New System.Windows.Forms.Button()
        Me.bHAPUSLIST = New System.Windows.Forms.Button()
        Me.bPILIHAN = New System.Windows.Forms.Button()
        Me.bKELUAR = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label1.Font = New System.Drawing.Font("Arial", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(-3, -2)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(920, 66)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "MENGHITUNG BARANG - BARANG ELEKTRONIK"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'NAMA
        '
        Me.NAMA.ForeColor = System.Drawing.Color.Black
        Me.NAMA.Location = New System.Drawing.Point(189, 108)
        Me.NAMA.Margin = New System.Windows.Forms.Padding(4)
        Me.NAMA.Name = "NAMA"
        Me.NAMA.Size = New System.Drawing.Size(177, 22)
        Me.NAMA.TabIndex = 1
        '
        'LV
        '
        Me.LV.ForeColor = System.Drawing.Color.Black
        Me.LV.Location = New System.Drawing.Point(36, 241)
        Me.LV.Margin = New System.Windows.Forms.Padding(4)
        Me.LV.Name = "LV"
        Me.LV.Size = New System.Drawing.Size(635, 181)
        Me.LV.TabIndex = 3
        Me.LV.UseCompatibleStateImageBehavior = False
        '
        'KODE
        '
        Me.KODE.ForeColor = System.Drawing.Color.Black
        Me.KODE.FormattingEnabled = True
        Me.KODE.Location = New System.Drawing.Point(189, 74)
        Me.KODE.Margin = New System.Windows.Forms.Padding(4)
        Me.KODE.Name = "KODE"
        Me.KODE.Size = New System.Drawing.Size(177, 24)
        Me.KODE.TabIndex = 4
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(32, 74)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 17)
        Me.Label2.TabIndex = 5
        Me.Label2.Text = "KODE BARANG"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(32, 108)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(109, 17)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "NAMA BARANG"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(32, 145)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(117, 17)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "HARGA SATUAN"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(32, 176)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(101, 17)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "JUMLAH JUAL"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(32, 209)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(107, 17)
        Me.Label6.TabIndex = 9
        Me.Label6.Text = "TOTAL HARGA"
        '
        'HARGA
        '
        Me.HARGA.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HARGA.ForeColor = System.Drawing.Color.Black
        Me.HARGA.Location = New System.Drawing.Point(189, 145)
        Me.HARGA.Margin = New System.Windows.Forms.Padding(4)
        Me.HARGA.Name = "HARGA"
        Me.HARGA.Size = New System.Drawing.Size(177, 23)
        Me.HARGA.TabIndex = 10
        '
        'JUMLAH
        '
        Me.JUMLAH.ForeColor = System.Drawing.Color.Black
        Me.JUMLAH.Location = New System.Drawing.Point(189, 177)
        Me.JUMLAH.Margin = New System.Windows.Forms.Padding(4)
        Me.JUMLAH.Name = "JUMLAH"
        Me.JUMLAH.Size = New System.Drawing.Size(177, 22)
        Me.JUMLAH.TabIndex = 11
        '
        'TOTAL
        '
        Me.TOTAL.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TOTAL.ForeColor = System.Drawing.Color.Black
        Me.TOTAL.Location = New System.Drawing.Point(189, 209)
        Me.TOTAL.Margin = New System.Windows.Forms.Padding(4)
        Me.TOTAL.Name = "TOTAL"
        Me.TOTAL.Size = New System.Drawing.Size(177, 23)
        Me.TOTAL.TabIndex = 12
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(687, 435)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(124, 17)
        Me.Label11.TabIndex = 28
        Me.Label11.Text = "NIM : 2021210069"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(686, 413)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(205, 17)
        Me.Label10.TabIndex = 27
        Me.Label10.Text = "NAMA : FERNANDO SAPUTRA"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Black
        Me.Label7.Location = New System.Drawing.Point(32, 427)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(207, 19)
        Me.Label7.TabIndex = 29
        Me.Label7.Text = "CARA MENGGUNAKAN : "
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(32, 447)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(609, 180)
        Me.Label8.TabIndex = 30
        Me.Label8.Text = resources.GetString("Label8.Text")
        '
        'TERIMAKASIH
        '
        Me.TERIMAKASIH.AutoSize = True
        Me.TERIMAKASIH.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TERIMAKASIH.ForeColor = System.Drawing.Color.Black
        Me.TERIMAKASIH.Location = New System.Drawing.Point(288, 435)
        Me.TERIMAKASIH.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.TERIMAKASIH.Name = "TERIMAKASIH"
        Me.TERIMAKASIH.Size = New System.Drawing.Size(374, 39)
        Me.TERIMAKASIH.TabIndex = 31
        Me.TERIMAKASIH.Text = "TERIMA KASIH >_<   "
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 300
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.BARANG_BARANG_by_Nando.My.Resources.Resources.FOTO_MERAH
        Me.PictureBox1.Location = New System.Drawing.Point(690, 241)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(152, 169)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 26
        Me.PictureBox1.TabStop = False
        '
        'bADD
        '
        Me.bADD.BackColor = System.Drawing.Color.DarkGray
        Me.bADD.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bADD.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bADD.ForeColor = System.Drawing.Color.Black
        Me.bADD.Image = Global.BARANG_BARANG_by_Nando.My.Resources.Resources._11
        Me.bADD.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bADD.Location = New System.Drawing.Point(447, 138)
        Me.bADD.Margin = New System.Windows.Forms.Padding(4)
        Me.bADD.Name = "bADD"
        Me.bADD.Size = New System.Drawing.Size(180, 42)
        Me.bADD.TabIndex = 16
        Me.bADD.Text = "ADD LIST"
        Me.bADD.UseVisualStyleBackColor = False
        '
        'bHAPUSLIST
        '
        Me.bHAPUSLIST.BackColor = System.Drawing.Color.DarkGray
        Me.bHAPUSLIST.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bHAPUSLIST.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bHAPUSLIST.ForeColor = System.Drawing.Color.Black
        Me.bHAPUSLIST.Image = Global.BARANG_BARANG_by_Nando.My.Resources.Resources._33
        Me.bHAPUSLIST.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bHAPUSLIST.Location = New System.Drawing.Point(525, 188)
        Me.bHAPUSLIST.Margin = New System.Windows.Forms.Padding(4)
        Me.bHAPUSLIST.Name = "bHAPUSLIST"
        Me.bHAPUSLIST.Size = New System.Drawing.Size(146, 45)
        Me.bHAPUSLIST.TabIndex = 15
        Me.bHAPUSLIST.Text = "    HAPUS LIST"
        Me.bHAPUSLIST.UseVisualStyleBackColor = False
        '
        'bPILIHAN
        '
        Me.bPILIHAN.BackColor = System.Drawing.Color.DarkGray
        Me.bPILIHAN.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bPILIHAN.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bPILIHAN.ForeColor = System.Drawing.Color.Black
        Me.bPILIHAN.Image = Global.BARANG_BARANG_by_Nando.My.Resources.Resources._38
        Me.bPILIHAN.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bPILIHAN.Location = New System.Drawing.Point(371, 188)
        Me.bPILIHAN.Margin = New System.Windows.Forms.Padding(4)
        Me.bPILIHAN.Name = "bPILIHAN"
        Me.bPILIHAN.Size = New System.Drawing.Size(146, 44)
        Me.bPILIHAN.TabIndex = 14
        Me.bPILIHAN.Text = "    HAPUS PILIH"
        Me.bPILIHAN.UseVisualStyleBackColor = False
        '
        'bKELUAR
        '
        Me.bKELUAR.BackColor = System.Drawing.Color.LawnGreen
        Me.bKELUAR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.bKELUAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bKELUAR.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bKELUAR.ForeColor = System.Drawing.Color.Black
        Me.bKELUAR.Image = Global.BARANG_BARANG_by_Nando.My.Resources.Resources._89
        Me.bKELUAR.Location = New System.Drawing.Point(740, 176)
        Me.bKELUAR.Margin = New System.Windows.Forms.Padding(4)
        Me.bKELUAR.Name = "bKELUAR"
        Me.bKELUAR.Size = New System.Drawing.Size(58, 57)
        Me.bKELUAR.TabIndex = 13
        Me.bKELUAR.Text = " EXIT"
        Me.bKELUAR.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.bKELUAR.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LawnGreen
        Me.ClientSize = New System.Drawing.Size(909, 670)
        Me.ControlBox = False
        Me.Controls.Add(Me.TERIMAKASIH)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.bADD)
        Me.Controls.Add(Me.bHAPUSLIST)
        Me.Controls.Add(Me.bPILIHAN)
        Me.Controls.Add(Me.bKELUAR)
        Me.Controls.Add(Me.TOTAL)
        Me.Controls.Add(Me.JUMLAH)
        Me.Controls.Add(Me.HARGA)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.KODE)
        Me.Controls.Add(Me.LV)
        Me.Controls.Add(Me.NAMA)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BARANG - BARANG by Nando"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Private WithEvents Timer1 As System.Windows.Forms.Timer
    Private WithEvents Label1 As System.Windows.Forms.Label
    Private WithEvents NAMA As System.Windows.Forms.TextBox
    Private WithEvents LV As System.Windows.Forms.ListView
    Private WithEvents KODE As System.Windows.Forms.ComboBox
    Private WithEvents Label2 As System.Windows.Forms.Label
    Private WithEvents Label3 As System.Windows.Forms.Label
    Private WithEvents Label4 As System.Windows.Forms.Label
    Private WithEvents Label5 As System.Windows.Forms.Label
    Private WithEvents Label6 As System.Windows.Forms.Label
    Private WithEvents HARGA As System.Windows.Forms.TextBox
    Private WithEvents JUMLAH As System.Windows.Forms.TextBox
    Private WithEvents TOTAL As System.Windows.Forms.TextBox
    Private WithEvents bKELUAR As System.Windows.Forms.Button
    Private WithEvents bPILIHAN As System.Windows.Forms.Button
    Private WithEvents bHAPUSLIST As System.Windows.Forms.Button
    Private WithEvents bADD As System.Windows.Forms.Button
    Private WithEvents Label11 As System.Windows.Forms.Label
    Private WithEvents Label10 As System.Windows.Forms.Label
    Private WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Private WithEvents Label7 As System.Windows.Forms.Label
    Private WithEvents Label8 As System.Windows.Forms.Label
    Private WithEvents TERIMAKASIH As System.Windows.Forms.Label

End Class
