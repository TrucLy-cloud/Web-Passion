using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Store.Models 
{
   
    // 1. VALIDATION CHO KHÁCH HÀNG (CUSTOMER) Dùng cho: Đăng ký, Cập nhật hồ sơ, Trang thanh toán
  
    [MetadataType(typeof(Customer.Metadata))]
    public partial class Customer
    {
        sealed class Metadata
        {
            [Display(Name = "Tên đăng nhập")]
            [Required(ErrorMessage = "{0} không được để trống")]
            [StringLength(50, ErrorMessage = "{0} không được quá 50 ký tự")]
            public string Username { get; set; }

            [Display(Name = "Họ và tên")]
            [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
            [StringLength(100, ErrorMessage = "Tên quá dài")]
            public string CustomerName { get; set; }

            [Display(Name = "Số điện thoại")]
            [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
            [Phone(ErrorMessage = "Số điện thoại không đúng định dạng")]
            [StringLength(15, ErrorMessage = "SĐT không quá 15 số")]
            public string CustomerPhone { get; set; }

            [Display(Name = "Email")]
            [EmailAddress(ErrorMessage = "Email không hợp lệ")]
            public string CustomerEmail { get; set; }

            [Display(Name = "Địa chỉ nhận hàng")]
            [Required(ErrorMessage = "Vui lòng nhập địa chỉ để giao hàng")]
            public string CustomerAddress { get; set; }
        }
    }

   
    //  VALIDATION CHO SÁCH (PRODUCT) Dùng cho: Admin khi Thêm mới hoặc Sửa sách

    [MetadataType(typeof(Product.Metadata))]
    public partial class Product
    {
        sealed class Metadata
        {
            [Display(Name = "Tên sách")]
            [Required(ErrorMessage = "Vui lòng nhập tên sách")]
            public string ProductName { get; set; }

            [Display(Name = "Giá bán")]
            [Required(ErrorMessage = "Vui lòng nhập giá bán")]
            [Range(1000, 100000000, ErrorMessage = "Giá bán phải từ 1.000đ trở lên")]
            [DisplayFormat(DataFormatString = "{0:0,0} đ", ApplyFormatInEditMode = false)]
            public decimal ProductPrice { get; set; }

            [Display(Name = "Số lượng tồn")]
            [Required(ErrorMessage = "Vui lòng nhập số lượng")]
            [Range(0, 10000, ErrorMessage = "Số lượng tồn kho phải lớn hơn hoặc bằng 0")]
            public int StockQuantity { get; set; }

            [Display(Name = "Mô tả sách")]
            public string ProductDescription { get; set; }

            [Display(Name = "Ảnh bìa")]
            public string ProductImage { get; set; }
        }
    }

    // VALIDATION CHO USER (Dùng cho trang Đăng nhập)

    [MetadataType(typeof(User.Metadata))]
    public partial class User
    {
        sealed class Metadata
        {
            [Display(Name = "Tên đăng nhập")]
            [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
            public string Username { get; set; }

            [Display(Name = "Mật khẩu")]
            [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
            [DataType(DataType.Password)]
            public string Password { get; set; }
        }
    }
}