using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using AForge.Video;
using AForge.Video.DirectShow;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.QrCode.Internal;
using System.Windows.Media.Imaging;
using OpenCV.Net;
using Mat = OpenCvSharp.Mat;
using ZXing.Datamatrix.Internal;
using FontAwesome.Sharp;
using PBL3_QuanLyQuanCafe.DTO;
using Newtonsoft.Json;
using Point = System.Drawing.Point;
using QRCoder;
using QRCode = QRCoder.QRCode;
using System.Windows.Media.Media3D;
namespace PBL3_QuanLyQuanCafe
{
    public partial class fQRcodeScanner : Form
    {
        private VideoCapture videoCapture;
        private bool isProcessingFrame = false;
        private BarcodeReader reader;
        public fQRcodeScanner()
        {
            InitializeComponent();
            HoaDon hd = new HoaDon("12345abc","Tôm",5,100000,500000);
            Bitmap qrCodeImage = CreateQRCode(hd);

            // Hiển thị mã QR code trên PictureBox
            ptrContaiQRCode.Image = qrCodeImage;
        }
        private Bitmap CreateQRCode(object data)
        {
            // Chuyển đối tượng thành chuỗi JSON thành string
            string jsonString = JsonConvert.SerializeObject(data);

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(jsonString, QRCodeGenerator.ECCLevel.H);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    Bitmap qrCodeImage = qrCode.GetGraphic(2);
                    return qrCodeImage;
                }
            }

        }
        private void fQRcodeScanner_Load(object sender, EventArgs e)
        {
            // Khởi tạo camera
            videoCapture = new VideoCapture(0);

            // Đảm bảo rằng camera đã được khởi tạo thành công
            if (!videoCapture.IsOpened())
            {
                lblTitle.Text = "Không thể mở camera!";
                return;
            }

            // Tạo đối tượng BarcodeReader để đọc mã QR
            reader = new BarcodeReader
            {
                Options = new ZXing.Common.DecodingOptions
                {
                    PossibleFormats = new List<BarcodeFormat> { BarcodeFormat.QR_CODE }
                }
            };

            // Bắt đầu lấy hình ảnh từ camera
            Application.Idle += ProcessFrame;
        }
        private void ProcessFrame(object sender, EventArgs e)
        {
            if (isProcessingFrame)
                return;

            isProcessingFrame = true;

            // Đọc frame từ camera
            Mat frame = new Mat();
            videoCapture.Read(frame);

            // Kiểm tra xem frame có hợp lệ hay không
            if (frame.Empty())
            {
                isProcessingFrame = false;
                return;
            }

            // Chuyển đổi frame thành hình ảnh Bitmap để hiển thị trong PictureBox
            Bitmap bitmap = BitmapConverter.ToBitmap(frame);
            ptb.Image = bitmap;

            // Chuyển đổi Bitmap thành BitmapSource
            BitmapSource bitmapSource = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                bitmap.GetHbitmap(),
                IntPtr.Zero,
                System.Windows.Int32Rect.Empty,
                BitmapSizeOptions.FromWidthAndHeight(bitmap.Width, bitmap.Height));

            // Phát hiện và giải mã mã QR từ hình ảnh
            Result result = reader.Decode(bitmapSource);

            // Kiểm tra kết quả
            if (result != null)
            {
                string qrCodeData = result.Text;
                txtResultQRCode.Text = qrCodeData;
                lblTitle.Text = "Mã QR đã được phát hiện!";
            }

            isProcessingFrame = false;
        }

        private void fQRcodeScanner_FormClosed(object sender, FormClosedEventArgs e)
        {
            videoCapture.Release();
        }
    }
}
