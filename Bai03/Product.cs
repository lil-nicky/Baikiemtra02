
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;

namespace QuanLySieuThiMDI
{
    // Lớp cơ sở hỗ trợ Data Binding
    public abstract class NotifyObject : INotifyPropertyChanged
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

        protected void OnPropertyChanged(
            [CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }

    // Sản phẩm siêu thị
    public class Product : NotifyObject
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

        public string ImagePath
        {
            get => _imagePath;
            set
            {
                if (_imagePath == value)
                    return;

                _imagePath = value ?? "";

                OnPropertyChanged();

                OnPropertyChanged(nameof(ImageFileName));
            }
        }

        public string ImageFileName
        {
            get => string.IsNullOrWhiteSpace(ImagePath)
                ? ""
                : Path.GetFileName(ImagePath);
        }
    }

    // Lịch sử nhập xuất
    public class StockTransaction
    {
        public DateTime TransactionDate { get; set; }

        public string ProductId { get; set; }

        public string ProductName { get; set; }

        public string TransactionType { get; set; }

        public int Quantity { get; set; }

        public int BeforeQuantity { get; set; }

        public int AfterQuantity { get; set; }
    }

    // Quản lý dữ liệu dùng chung giữa các Form
    public static class SupermarketData
    {
        public static BindingList<Product> Products { get; } =
            new BindingList<Product>();

        public static BindingList<StockTransaction> Transactions { get; } =
            new BindingList<StockTransaction>();

        static SupermarketData()
        {
            // Dữ liệu mẫu
            Products.Add(new Product
            {
                ProductId = "SP0001",
                ProductName = "Laptop Dell",
                Category = "Điện tử",
                Price = 15000000,
                Quantity = 10
            });

            Products.Add(new Product
            {
                ProductId = "SP0002",
                ProductName = "Chuột Logitech",
                Category = "Phụ kiện",
                Price = 350000,
                Quantity = 20
            });

            Products.Add(new Product
            {
                ProductId = "SP0003",
                ProductName = "Bàn phím cơ",
                Category = "Phụ kiện",
                Price = 850000,
                Quantity = 15
            });
        }

        public static string GenerateProductId()
        {
            int maxId = 0;

            foreach (Product product in Products)
            {
                if (product.ProductId.StartsWith(
                    "SP",
                    StringComparison.OrdinalIgnoreCase))
                {
                    int number;

                    if (int.TryParse(
                        product.ProductId.Substring(2),
                        out number))
                    {
                        maxId = Math.Max(maxId, number);
                    }
                }
            }

            return "SP" + (maxId + 1).ToString("D4");
        }
    }
}
