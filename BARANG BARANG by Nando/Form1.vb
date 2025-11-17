Public Class Form1
    Dim THAKS As Integer
    Dim TEKS As String
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LV.Columns.Add("KODE", 60, HorizontalAlignment.Center)
        LV.Columns.Add("NAMA BARANG", 130, HorizontalAlignment.Center)
        LV.Columns.Add("HARGA BARANG", 100, HorizontalAlignment.Center)
        LV.Columns.Add("JUMLAH", 80, HorizontalAlignment.Center)
        LV.Columns.Add("TOTAL HARGA", 100, HorizontalAlignment.Center)
        KODE.Items.Add("TV-101")
        KODE.Items.Add("KU-111")
        KODE.Items.Add("RA-301")
        KODE.Items.Add("HP-281")
        KODE.Items.Add("KA-120")
        KODE.Items.Add("DVD-543")
        TEKS = TERIMAKASIH.Text
        LV.View = View.Details
        LV.GridLines = True
        LV.FullRowSelect = True
    End Sub
    Private Sub bKELUAR_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bKELUAR.Click
        Dim PESAN As String
        PESAN = MsgBox("Yakin Ingin Keluar ?", MsgBoxStyle.Question + vbYesNo, "TERIMA KASIH YA >_<")
        If PESAN = vbYes Then
            End
        End If
    End Sub
    Private Sub KODE_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles KODE.SelectedIndexChanged
        Dim XKODE As String
        XKODE = Microsoft.VisualBasic.Left(KODE.Text, 2)
        Select Case XKODE
            Case "TV"
                NAMA.Text = "TELEVESI"
                HARGA.Text = "Rp 2.000.000"
            Case "KU"
                NAMA.Text = "KULKAS"
                HARGA.Text = "Rp 1.500.000"
            Case "RA"
                NAMA.Text = "RADIO CASETTE"
                HARGA.Text = "Rp 750.000"
            Case "HP"
                NAMA.Text = "HANDPHONE"
                HARGA.Text = "Rp 3.500.000"
            Case "KA"
                NAMA.Text = "KIPAS ANGIN"
                HARGA.Text = "Rp 320.000"
            Case "DVD"
                NAMA.Text = "DVD PLAYER"
                HARGA.Text = "Rp 550.000"
        End Select
        JUMLAH.Text = ""
        TOTAL.Text = ""
        JUMLAH.Focus()
    End Sub
    Private Sub JUMLAH_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles JUMLAH.KeyPress
        If (Asc(e.KeyChar) = 13) Then
            If KODE.Text <> "" And JUMLAH.Text <> "" Then
                TOTAL.Text = HARGA.Text * JUMLAH.Text
            Else
                MsgBox("Masih Ada Data Yang Kosong", _
                       MsgBoxStyle.Exclamation, "Info")
            End If
        End If
    End Sub
    Private Sub bADD_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bADD.Click
        If KODE.Text <> "" And JUMLAH.Text <> "" Then
            Dim ITEM As New ListViewItem
            ITEM.Text = KODE.Text
            ITEM.SubItems.Add(NAMA.Text)
            ITEM.SubItems.Add(HARGA.Text)
            ITEM.SubItems.Add(JUMLAH.Text)
            ITEM.SubItems.Add(TOTAL.Text)
            LV.Items.Add(ITEM)
            Call HAPUS()
            KODE.Focus()
        Else
            MsgBox("Masih Ada Data Yang Kosong", _
                   MsgBoxStyle.Exclamation, "Info")
        End If
    End Sub
    Private Sub bHAPUSLIST_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bHAPUSLIST.Click
        LV.Items.Clear()
    End Sub
    Private Sub bPILIHAN_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bPILIHAN.Click
        LV.Items.Remove(LV.SelectedItems(0))
    End Sub
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        TERIMAKASIH.Text = THAKS
        TEKS = Microsoft.VisualBasic.Right(TEKS, Len(TEKS) - 1) & Microsoft.VisualBasic.Left(TEKS, 1)
        TERIMAKASIH.Text = TEKS
    End Sub
    Private Sub TOTAL_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TOTAL.TextChanged
        bADD.Focus()
    End Sub
    Sub HAPUS()
        KODE.Text = ""
        NAMA.Text = ""
        HARGA.Text = ""
        JUMLAH.Text = ""
        TOTAL.Text = ""
    End Sub
End Class
