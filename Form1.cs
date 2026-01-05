 using System;
using System.Drawing;
using System.Windows.Forms;
using QRCoder;
using QRCodeGen = QRCoder.QRCodeGenerator; // Alias to avoid conflict

namespace QRCodeGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            // Main Window Settings
            this.Text = "QR Code Generator";
            this.Size = new Size(600,600 );

            // Text Input
            var txtInput = new TextBox
            {
                Multiline = true,
                PlaceholderText = "Enter text or URL...",
                Size = new Size(500, 100),
                Location = new Point(20, 20)
            };

            // Generate Button
            var btnGenerate = new Button
            {
                Text = "Generate QR Code",
                Location = new Point(20, 130),
                Size = new Size(150, 40)
            };

            // Save Button
            var btnSave = new Button
            {
                Text = "Save as PNG",
                Location = new Point(180, 130),
                Size = new Size(150, 40),
                Enabled = false // Disabled until QR is generated
            };

            // QR Code Picture Box
            var picQR = new PictureBox
            {
                Size = new Size(250, 250),
                Location = new Point(150, 180),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            // Dark Color Picker (Optional)
            var lblDarkColor = new Label { Text = "Dark Color:", Location = new Point(20, 190) };
            var colorDark = new ComboBox
            {
                Items = { "Black", "Blue", "Red", "Green" },
                SelectedIndex = 0,
                Location = new Point(20, 210),
                Size = new Size(100, 30)
            };

            // Light Color Picker (Optional)
            var lblLightColor = new Label { Text = "Light Color:", Location = new Point(20, 250) };
            var colorLight = new ComboBox
            {
                Items = { "White", "Yellow", "Gray","Pink" },
                SelectedIndex = 0,
                Location = new Point(20, 270),
                Size = new Size(100, 30)
            };

            // Event Handlers
            btnGenerate.Click += (s, e) => GenerateQR(txtInput.Text, picQR, colorDark.Text, colorLight.Text);
            btnSave.Click += (s, e) => SaveQR(picQR.Image);

            // Add Controls to Form
            this.Controls.AddRange(new Control[] {
                txtInput, btnGenerate, btnSave, picQR,
                lblDarkColor, colorDark, lblLightColor, colorLight
            });
        }

        private void GenerateQR(string text, PictureBox picBox, string darkColor, string lightColor)
        {
            if (string.IsNullOrEmpty(text))
            {
                MessageBox.Show("Please enter text or URL!");
                return;
            }
            // Convert color names to Color objects
            Color darkClr = Color.FromName(darkColor);
            Color lightClr = Color.FromName(lightColor);

            // Generate QR Code
            QRCodeGen qrGenerator = new QRCodeGen();
            QRCodeData qrData = qrGenerator.CreateQrCode(text, QRCodeGen.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrData);

            Bitmap qrImage = qrCode.GetGraphic(20, darkClr, lightClr, true);
            picBox.Image = qrImage;

            // Enable Save button
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn && btn.Text == "Save as PNG")
                    btn.Enabled = true;
            }
        }

        private void SaveQR(Image qrImage)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "PNG Image|*.png";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    qrImage.Save(saveDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                    MessageBox.Show("QR Code saved successfully!");
                }
            }
        }
    }
}
