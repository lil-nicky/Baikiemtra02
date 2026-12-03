
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace QuanLyKho
{
    // Lớp hỗ trợ Data Binding
    public abstract class InventoryNotifyObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void SetProperty<T>(
            ref T field,
            T value,
            [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return;

            field = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }

        protected void NotifyPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }

    // Thông tin sản phẩm
    public class Product : InventoryNotifyObject
    {
        private string _productId = "";
        private string _productName = "";
        private string _category = "";
        private decimal _price;
        private int _quantity;
        private string _imagePath = "";

        public string ProductId
        {
            get => _productId;
            set => SetProperty(ref _productId, value ?? "");
        }

        public string ProductName
        {
            get => _productName;
            set => SetProperty(ref _productName, value ?? "");
        }

        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value ?? "");
        }

        public decimal Price
        {
            get => _price;
            set => SetProperty(ref _price, value);
        }

        public int Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        // Đường dẫn ảnh sản phẩm
        public string ImagePath
        {
            get => _imagePath;
            set
            {
                if (_imagePath == value)
                    return;

                _imagePath = value ?? "";

                NotifyPropertyChanged();

                NotifyPropertyChanged(nameof(ImageFileName));
            }
        }

        // Chỉ lấy tên file ảnh để hiển thị trên Grid
        public string ImageFileName
        {
            get
            {
                return string.IsNullOrWhiteSpace(ImagePath)
                    ? ""
                    : Path.GetFileName(ImagePath);
            }
        }
    }

    // Đối tượng trung gian liên kết các Control nhập liệu
    public class ProductEditor : InventoryNotifyObject
    {
        private string _productId = "";
        private string _productName = "";
        private string _category = "";
        private string _priceText = "";
        private decimal _quantity;
        private string _imagePath = "";

        public string ProductId
        {
            get => _productId;
            set => SetProperty(ref _productId, value ?? "");
        }

        public string ProductName
        {
            get => _productName;
            set => SetProperty(ref _productName, value ?? "");
        }

        public string Category
        {
            get => _category;
            set => SetProperty(ref _category, value ?? "");
        }

        public string PriceText
        {
            get => _priceText;
            set => SetProperty(ref _priceText, value ?? "");
        }

        public decimal Quantity
        {
            get => _quantity;
            set => SetProperty(ref _quantity, value);
        }

        public string ImagePath
        {
            get => _imagePath;
            set => SetProperty(ref _imagePath, value ?? "");
        }
    }
}
