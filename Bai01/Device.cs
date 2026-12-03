
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace WindowsFormsApp2
{
    // Lớp hỗ trợ thông báo khi dữ liệu thay đổi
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
    }

    // Lớp thiết bị điện tử
    public class Device : NotifyObject
    {
        private string _deviceId = "";
        private string _deviceName = "";
        private string _category = "";
        private decimal _price;
        private int _quantity;

        public string DeviceId
        {
            get { return _deviceId; }
            set { SetProperty(ref _deviceId, value ?? ""); }
        }

        public string DeviceName
        {
            get { return _deviceName; }
            set { SetProperty(ref _deviceName, value ?? ""); }
        }

        public string Category
        {
            get { return _category; }
            set { SetProperty(ref _category, value ?? ""); }
        }

        public decimal Price
        {
            get { return _price; }
            set { SetProperty(ref _price, value); }
        }

        public int Quantity
        {
            get { return _quantity; }
            set { SetProperty(ref _quantity, value); }
        }
    }

    // Lớp trung gian Data Binding cho Form
    public class DeviceEditor : NotifyObject
    {
        private string _deviceId = "";
        private string _deviceName = "";
        private string _category = "";
        private string _priceText = "";
        private decimal _quantity;

        public string DeviceId
        {
            get { return _deviceId; }
            set { SetProperty(ref _deviceId, value ?? ""); }
        }

        public string DeviceName
        {
            get { return _deviceName; }
            set { SetProperty(ref _deviceName, value ?? ""); }
        }

        public string Category
        {
            get { return _category; }
            set { SetProperty(ref _category, value ?? ""); }
        }

        public string PriceText
        {
            get { return _priceText; }
            set { SetProperty(ref _priceText, value ?? ""); }
        }

        public decimal Quantity
        {
            get { return _quantity; }
            set { SetProperty(ref _quantity, value); }
        }
    }
}
