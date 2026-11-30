create database Tra_Luoi;
go

use Tra_Luoi;
go

/* products */

Create table Category (
    CatID CHAR(5) Primary key,
    CatName NVARCHAR(50) not null
);
GO


Create table Discount (
    DiscountID CHAR(7) Primary key,
    Code VARCHAR(10) UNIQUE not null,
    DiscountType NVARCHAR(30) not null,
    Value DECIMAL(10,2) not null,
    MinOrderValue DECIMAL(10,2) DEFAULT 0.00,
    StartDate DATE not null,
    EndDate DATE not null,
    IsActive BIT DEFAULT 1
);
GO


Create table [Order] (
    OrderID CHAR(5) Primary key,
    OrderCode NVARCHAR(50) not null,
    OrderDate DATETIME DEFAULT GETDATE(),
    DiscountID CHAR(7) NULL,
    DiscountAmount MONEY DEFAULT 0,
    PaymentMethod NVARCHAR(30) not null,
    PaymentStatus NVARCHAR(15) DEFAULT N'UNPAID',
    SubTotal MONEY not null,
    TotalAmount MONEY not null,
    Status NVARCHAR(15) DEFAULT N'PENDING',
    CustomerName NVARCHAR(50) not null,
    CustomerPhone VARCHAR(20) not null,
    CustomerEmail NVARCHAR(70) NULL,
    CustomerAddress NVARCHAR(70) NULL,
    Note NVARCHAR(100) NULL,
    FOREIGN KEY (DiscountID) REFERENCES Discount(DiscountID)
);
GO


Create table Product (
    ProductID NVARCHAR(10) Primary key,
    ProductName NVARCHAR(70) not null,
    ProductImage NVARCHAR(255) NULL,
    ProductPrice MONEY not null,
    CatID CHAR(5) not null,
    Description NVARCHAR(255) NULL,
    IsAvailable BIT DEFAULT 1,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (CatID) REFERENCES Category(CatID)
);
GO


Create table OrderDetail (
    OrderDetailID NVARCHAR(20) Primary key,
    OrderID CHAR(5) not null,
    ProductID NVARCHAR(10) not null,
    UnitPrice MONEY not null,
    Size CHAR(10) DEFAULT 'M',
    Quantity INT not null,
    SugarLevel NVARCHAR(10) DEFAULT N'100%',
    IceLevel NVARCHAR(10) DEFAULT N'100%',
    Note NVARCHAR(255) NULL,
    FOREIGN KEY (OrderID) REFERENCES [Order](OrderID),
    FOREIGN KEY (ProductID) REFERENCES Product(ProductID)
);
GO


Create table Topping (
    ToppingID CHAR(7) Primary key,
    ToppingName NVARCHAR(30) not null,
    Price MONEY not null,
    IsAvailable BIT DEFAULT 1
);
GO


Create table OrderDetail_Topping (
    OrderDetail_ToppingID CHAR(7) Primary key,
    OrderDetailID NVARCHAR(20) not null,
    ToppingID CHAR(7) not null,
    Price MONEY not null,
    FOREIGN KEY (OrderDetailID) REFERENCES OrderDetail(OrderDetailID),
    FOREIGN KEY (ToppingID) REFERENCES Topping(ToppingID)
);
GO

/*Recruiment */
Create table Store (
Store_ID int not null primary key,
Store_Code varchar (30) unique not null,
Store_Name nvarchar (100) not null,
Location_Type nvarchar (100) not null,
City nvarchar (100) not null,
District nvarchar (70) not null,
Address nvarchar (100) not null,
Hotline nvarchar (70) ,
Opening_Hours time(0) ,
Closed_Hours time (0) 
);
go


Create table Jobs (
Job_id int not null primary key,
Title nvarchar (255) not null,
Category nvarchar (255) not null,
Employment_Type varchar (70),
Salary_min money not null,
Salary_max money not null,
Salary_Unit nvarchar(20) not null,
Description nvarchar(max) not null,
Requirements nvarchar(max) not null,
Benefits nvarchar (max) not null,
Status varchar (20) not null,
Created_At datetime not null
);
go

Create table Job_Stores(
Job_Store_ID int not null primary key,
Job_ID int,
Store_ID int not null,
Headcount int default(1) not null,
foreign key (Store_ID) references Store (Store_ID),
foreign key (Job_ID) references Jobs (Job_ID)
);
ALTER TABLE Job_Stores
ADD Title NVARCHAR(255),
    Category NVARCHAR(255),
    Employment_Type VARCHAR(70),
    Created_At DATETIME,
    Application_Deadline DATE;

Create table Candidates (
Candidates_ID int not null primary key,
Full_Name nvarchar(70) not null,
Phone varchar (15) not null unique,
Email varchar(150) not null unique,
Date_Of_Birth DATE not null,
Cv_File_Url varchar(1000),
Preferred_Shifts nvarchar(100),
Created_at datetime
);
go

Create table Applications (
Application_ID int not null primary key,
Job_ID int not null,
Candidates_ID int,
Preferred_Store_ID int,
Status varchar(30),
Hr_Note nvarchar(1000),
Applied_At datetime,
foreign key (Job_ID) references Jobs (Job_ID),
foreign key (Candidates_ID) references Candidates (Candidates_ID),
foreign key (Preferred_Store_ID) references Store (Store_ID)
);
go


-- Products
-- 1. Gộp Insert Danh mục Sản phẩm (Category)
INSERT INTO Category (CatID, CatName) VALUES 
('CAT01', N'Cà Phê'),
('CAT02', N'Trà Sữa & Trà Trái Cây'),
('CAT03', N'Sinh Tố & Trái Cây'),
('CAT04', N'Nước Ép Tươi');
GO

-- 2. Gộp Insert Toàn bộ 6 Sản phẩm (Product)
INSERT INTO Product (ProductID, ProductName, ProductImage, ProductPrice, CatID, Description, IsAvailable, IsActive) VALUES 
('PRO001', N'Cappuccino', N'/img/z7955591107600_7db1d394557e9abb8bb1b7536a735274.jpg', 30000, 'CAT01', N'Kết hợp giữa Espresso đậm vị, sữa tươi nóng và lớp bọt sữa mịn từ hạt Arabica rang vừa. Thích hợp dùng nóng hoặc lạnh.', 1, 1),
('PRO002', N'Milk Tea', N'/images/products/milk-tea.jpg', 30000, 'CAT02', N'Trà Sữa pha từ trà đen nguyên lá kết hợp cùng sữa tươi và trân châu dai mềm. Vị trà thơm, béo nhẹ, ngọt thanh mát lạnh.', 1, 1),
('PRO003', N'Avocado Smoothie', N'/images/products/avocado-smoothie.jpg', 35000, 'CAT03', N'Sinh tố Bơ xay từ bơ tươi tuyển chọn kết hợp cùng sữa tươi, sữa đặc và đá. Vị béo ngậy, thơm mịn, giàu vitamin và chất béo tốt.', 1, 1),
('PRO004', N'Strawberry Juice', N'/images/products/strawberry-juice.jpg', 35000, 'CAT04', N'Nước ép Dâu làm từ dâu tây tươi nguyên chất, ép trực tiếp không phẩm màu. Hương vị chua ngọt tự nhiên, thanh mát, bổ sung Vitamin C.', 1, 1),
('PRO005', N'Lemongrass Lychee Tea', N'/images/products/lemongrass-lychee-tea.jpg', 35000, 'CAT02', N'Trà Vải Vị Sả kết hợp giữa trà đen thơm đậm, vải tươi ngọt thanh và hương sả tự nhiên. Vị ngọt dịu, hương thơm dễ chịu, thanh mát dùng lạnh.', 1, 1),
('PRO006', N'Mulberry Juice', N'/images/products/mulberry-juice.jpg', 30000, 'CAT04', N'Nước ép Dâu Tằm chế biến từ dâu tằm tươi tuyển chọn, vị chua ngọt tự nhiên, giàu vitamin và chất chống oxy hóa giúp giải khát mỗi ngày.', 1, 1),
('PRO007', N'Fresh Cantaloupe Juice', N'/img/Gemini_Generated_Image_521q48521q48521q.png', 30000, 'CAT04', N'Nước ép Dưa Lưới được chế biến từ dưa lưới tươi tuyển chọn, vị ngọt thanh tự nhiên, hương thơm dịu nhẹ, giàu vitamin và khoáng chất giúp giải khát và bổ sung năng lượng mỗi ngày.',1,1),
('PRO008', N'Orange Juice', N'z7955591114889_cd82d55e0fe2b419e62f4414ed2d7759.jpg',20000, 'CAT04',N'Nước ép Cam được chế biến từ những quả cam tươi tuyển chọn, vị chua ngọt hài hòa, hương thơm tươi mát, giàu vitamin C giúp giải khát và bổ sung dưỡng chất mỗi ngày.',1,1),
('PRO009', N'Crème Brûlée Milk Tea', N'z7955591118805_fe392e14a99ece4117c4e9929f70df88.jpg', 35000, 'CAT01', N'Trà sữa Crème Brûlée kết hợp trà sữa thơm béo, kem trứng custard mịn màng và trân châu dai mềm. Lớp đường caramel khò cháy nhẹ trên bề mặt tạo vị ngọt dịu, béo ngậy cùng hương thơm hấp dẫn.',1,1),
('PRO010', N'Coconut Kumquat Drink', N'z7955591122776_a62d0510c6368ee2f32266696ef6c322.jpg', 18000, 'CAT02' , N'Dừa Tắc được pha chế từ nước dừa tươi thanh mát kết hợp cùng nước cốt tắc chua dịu, tạo nên hương vị chua ngọt hài hòa, thơm nhẹ và sảng khoái. Thức uống giúp giải khát hiệu quả, mang đến cảm giác tươi mát trong từng ngụm.',1,1),
('PRO011', N'Apple Smoothie' , N'z7955591125467_61e5e6aa4676ee32c2efdd3ee5f67783.jpg', 25000, 'CAT03', N'Sinh tố Táo được chế biến từ những quả táo tươi tuyển chọn, xay nhuyễn cùng sữa tạo nên kết cấu sánh mịn, vị ngọt thanh tự nhiên và hương thơm dịu nhẹ. Thức uống mang đến cảm giác tươi mát, béo nhẹ và hấp dẫn trong từng ngụm.',1,1),
('PRO012', N'Taro Smoothie', N'z7955591118814_4a433101ab92c85db0951439b19d7ce6.jpg',25000, 'CAT03', N'Sinh tố Khoai Môn được chế biến từ khoai môn tươi tuyển chọn, xay nhuyễn cùng sữa tạo nên kết cấu sánh mịn, vị ngọt dịu, béo bùi tự nhiên và hương thơm đặc trưng. Thức uống mang đến cảm giác thơm ngon, béo ngậy và hấp dẫn trong từng ngụm.',1,1);
GO

-- 3. Insert Danh mục Topping
INSERT INTO Topping (ToppingID, ToppingName, Price, IsAvailable) VALUES
('TOP0001', N'Trân Châu Đen Hoàng Kim', 10000, 1);
GO

-- 4. Insert 1 Đơn hàng mẫu chứa toàn bộ các món ([Order])
-- Tổng giá trị món (225.000) + Topping (10.000) = TotalAmount (235.000)
INSERT INTO [Order] (OrderID, OrderCode, OrderDate, DiscountID, DiscountAmount, PaymentMethod, PaymentStatus, SubTotal, TotalAmount, Status, CustomerName, CustomerPhone, CustomerEmail, CustomerAddress, Note) VALUES
('ORD01', N'ORD-20261112-01', GETDATE(), NULL, 0, N'MOMO', N'PAID', 225000, 235000, N'BREWING', N'Nguyễn Văn A', '0901234567', N'nguyenvana@gmail.com', N'123 Nguyễn Huệ, Quận 1', N'Giao trước 10h');
GO

-- 5. Gộp Insert Chi tiết toàn bộ 6 món được đặt (OrderDetail)
INSERT INTO OrderDetail (OrderDetailID, OrderID, ProductID, UnitPrice, Size, Quantity, SugarLevel, IceLevel, Note) VALUES 
('DTL00001', 'ORD01', 'PRO001', 30000, 'L', 2, N'50%', N'HOT', N'Làm nhiều bọt sữa giúp em'),
('DTL00002', 'ORD01', 'PRO002', 30000, 'M', 1, N'70%', N'50%', N'Giao ít đá giúp em'),
('DTL00003', 'ORD01', 'PRO003', 35000, 'L', 1, N'50%', N'100%', N'Xay mịn giúp em'),
('DTL00004', 'ORD01', 'PRO004', 35000, 'M', 1, N'70%', N'100%', N'Ít ngọt giúp em'),
('DTL00005', 'ORD01', 'PRO005', 35000, 'M', 1, N'50%', N'100%', N'Cho thêm đá giúp em'),
('DTL00006', 'ORD01', 'PRO006', 30000, 'M', 1, N'100%', N'100%', NULL);
GO

-- 6. Insert Topping đi kèm ly Trà Sữa (OrderDetail_Topping)
INSERT INTO OrderDetail_Topping (OrderDetail_ToppingID, OrderDetailID, ToppingID, Price) VALUES
('ODT0001', 'DTL00002', 'TOP0001', 10000);
GO
 
--Recruitment
insert into Store(Store_ID,Store_Code,Store_Name,Location_Type,City,District,Address,Hotline,Opening_Hours,Closed_Hours) values
(1, 'TL001', N'Trà Lười Hà Nội', N'Cửa hàng', N'Hà Nội', N'Ba Đình',
 N'Ba Đình, Hà Nội', NULL, '08:00', '22:00'),
(2, 'TL002', N'Trà Lười Cần Giuộc', N'Cửa hàng', N'Long An', N'Cần Giuộc',
 N'Cần Giuộc, Long An', NULL, '08:00', '22:00'),
(3, 'TL003', N'Trà Lười Hồ Chí Minh', N'Cửa hàng', N'Hồ Chí Minh', N'Quận 1',
 N'Quận 1, Hồ Chí Minh', NULL, '08:00', '22:00'),
(4, 'TL004', N'Trà Lười Hà Nam', N'Cửa hàng', N'Hà Nam', N'Phủ Lý',
 N'Phủ Lý, Hà Nam', NULL, '08:00', '22:00'),
(5, 'TL005', N'Trà Lười Thanh Hóa', N'Cửa hàng', N'Thanh Hóa', N'Thanh Hóa',
 N'Thành phố Thanh Hóa', NULL, '08:00', '22:00'),
(6, 'TL006', N'Trà Lười Nam Định', N'Cửa hàng', N'Nam Định', N'Nam Định',
 N'Thành phố Nam Định', NULL, '08:00', '22:00'),
(7, 'TL007', N'Trà Lười Hải Dương', N'Cửa hàng', N'Hải Dương', N'Hải Dương',
 N'Thành phố Hải Dương', NULL, '08:00', '22:00'),
(8, 'TL008', N'Trà Lười Long Hậu', N'Cửa hàng', N'Long An', N'Cần Giuộc',
 N'Khu công nghiệp Long Hậu, Long An', NULL, '08:00', '22:00');
GO
Create table Jobs (
Job_id int not null primary key,
Title nvarchar (255) not null,
Category nvarchar (255) not null,
Employment_Type varchar (70),
Salary_min money not null,
Salary_max money not null,
Salary_Unit nvarchar(20) not null,
Description nvarchar(max) not null,
Requirements nvarchar(max) not null,
Benefits nvarchar (max) not null,
Status varchar (20) not null,
Created_At datetime not null
insert into Jobs(Job_id,Title,Category,Employment_Type,Salary_min,Salary_max,Salary_Unit,Description,Requirements,Benefits,Status,Created_At) values
(1, N'[HÀ NỘI] NHÂN VIÊN FULLTIME',
 N'Khối cửa hàng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Thực hiện công việc phục vụ khách hàng, chuẩn bị đồ uống và vận hành cửa hàng theo quy trình.',
 N'Tốt nghiệp THPT, có tinh thần trách nhiệm, giao tiếp tốt và có khả năng làm việc theo ca.',
 N'Được đào tạo nghiệp vụ, làm việc trong môi trường năng động và hưởng chế độ theo quy định.',
 'Active', '2026-08-14'),
(2, N'[Cần Giuộc] - Trưởng Nhóm Sản Xuất',
 N'Khối chuỗi cung ứng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Giám sát hoạt động sản xuất, phân công công việc và theo dõi tiến độ sản xuất.',
 N'Có kinh nghiệm quản lý nhóm sản xuất, khả năng tổ chức và giải quyết vấn đề.',
 N'Được đào tạo chuyên môn và hưởng các chế độ theo chính sách công ty.',
 'Active', '2026-08-01'),
(3, N'[HCM] - R&D Intern',
 N'Khối văn phòng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Hỗ trợ nghiên cứu, thử nghiệm và phát triển sản phẩm đồ uống mới.',
 N'Có kiến thức cơ bản về thực phẩm, đồ uống hoặc công nghệ thực phẩm; ham học hỏi.',
 N'Được hướng dẫn nghiệp vụ và tiếp cận quy trình nghiên cứu phát triển sản phẩm.',
 'Active', '2026-08-11'),
(4, N'Category Procurement Officer (Capex, MRO) - For Store',
 N'Khối chuỗi cung ứng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Thực hiện công tác tìm kiếm nhà cung cấp, mua sắm và quản lý danh mục hàng hóa phục vụ cửa hàng.',
 N'Có kỹ năng đàm phán, giao tiếp và quản lý nhà cung cấp.',
 N'Được làm việc trong môi trường chuyên nghiệp và hưởng chế độ theo quy định.',
 'Active', '2026-08-10'),
(5, N'[HCM] Compensation & Benefits Specialist (C&B)',
 N'Khối văn phòng', 'Toàn thời gian',
 14000000, 18000000, N'VNĐ/tháng',
 N'Thực hiện công tác tính lương, thưởng, phúc lợi, bảo hiểm và quản lý dữ liệu nhân sự. Phối hợp xây dựng và triển khai chính sách đãi ngộ.',
 N'Tối thiểu 2 năm kinh nghiệm trong lĩnh vực C&B hoặc nhân sự. Am hiểu quy định về lao động, tiền lương và bảo hiểm.',
 N'Mức lương 14–18 triệu đồng/tháng; được hưởng chế độ bảo hiểm và phúc lợi theo quy định công ty.',
 'Active', '2026-08-04'),
(6, N'[HÀ NAM] GIÁM SÁT CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Giám sát hoạt động vận hành cửa hàng, kiểm soát chất lượng dịch vụ và hỗ trợ quản lý nhân viên.',
 N'Có kinh nghiệm trong lĩnh vực bán lẻ, dịch vụ hoặc quản lý cửa hàng; có kỹ năng lãnh đạo.',
 N'Được đào tạo quản lý và hưởng các chế độ theo quy định công ty.',
 'Active', '2026-08-01'),
(7, N'[HÀ NAM] TỔ TRƯỞNG CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Hỗ trợ quản lý cửa hàng, phân công công việc và giám sát nhân viên trong ca làm việc.',
 N'Có kỹ năng giao tiếp, quản lý nhóm và tinh thần trách nhiệm.',
 N'Được đào tạo nghiệp vụ quản lý và hưởng chế độ theo quy định.',
 'Active', '2026-08-01'),
(8, N'[THANH HÓA] TỔ TRƯỞNG CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Hỗ trợ điều phối hoạt động cửa hàng, quản lý nhân viên và đảm bảo chất lượng phục vụ.',
 N'Có khả năng làm việc nhóm, giao tiếp tốt và trách nhiệm trong công việc.',
 N'Được đào tạo nghiệp vụ và hưởng chế độ theo quy định công ty.',
 'Active', '2026-08-01'),
(9, N'[NAM ĐỊNH] GIÁM SÁT CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Giám sát hoạt động kinh doanh, vận hành và chất lượng dịch vụ tại cửa hàng.',
 N'Có kỹ năng quản lý, giải quyết tình huống và giám sát nhân viên.',
 N'Được đào tạo chuyên môn và hưởng các chế độ theo quy định.',
 'Active', '2026-08-01'),
(10, N'[HẢI DƯƠNG] TỔ TRƯỞNG CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Phối hợp quản lý hoạt động cửa hàng, phân công nhân viên và hỗ trợ phục vụ khách hàng.',
 N'Có tinh thần trách nhiệm, khả năng giao tiếp và tổ chức công việc.',
 N'Được đào tạo nghiệp vụ và hưởng chế độ theo quy định công ty.',
 'Active', '2026-08-01'),
(11, N'[Long Hậu] - Trợ Lý Kho',
 N'Khối chuỗi cung ứng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Hỗ trợ kiểm kê, tiếp nhận, sắp xếp và theo dõi hàng hóa trong kho.',
 N'Cẩn thận, trung thực, có khả năng sử dụng máy tính và quản lý số liệu.',
 N'Được đào tạo quy trình kho và hưởng chế độ theo quy định công ty.',
 'Active', '2026-08-01'),
(12, N'[Long An] HRBP Intern',
 N'Khối văn phòng', 'Toàn thời gian',
 0, 0, N'Thỏa thuận',
 N'Hỗ trợ bộ phận nhân sự trong công tác quản lý nhân sự, tổng hợp dữ liệu và triển khai hoạt động nhân sự.',
 N'Đang học hoặc mới tốt nghiệp ngành Quản trị nhân lực, Quản trị kinh doanh hoặc ngành liên quan.',
 N'Được hướng dẫn nghiệp vụ nhân sự và tích lũy kinh nghiệm thực tế.',
 'Active', '2026-08-01');
GO

insert into Job_Stores(Job_Store_ID,Job_ID,Store_ID,Headcount,Title,Category,Employment_Type,Created_At,Application_Deadline) values
(1, 1, 1, 5, N'[HÀ NỘI] NHÂN VIÊN FULLTIME',
 N'Khối cửa hàng', 'Toàn thời gian', '2026-08-14', '2026-12-31'),
(2, 2, 2, 2, N'[Cần Giuộc] - Trưởng Nhóm Sản Xuất',
 N'Khối chuỗi cung ứng', 'Toàn thời gian', '2026-08-01', '2026-09-30'),
(3, 3, 3, 2, N'[HCM] - R&D Intern',
 N'Khối văn phòng', 'Toàn thời gian', '2026-08-11', '2026-09-10'),
(4, 4, 3, 1, N'Category Procurement Officer (Capex, MRO) - For Store',
 N'Khối chuỗi cung ứng', 'Toàn thời gian', '2026-08-10', '2026-09-09'),
(5, 5, 3, 1, N'[HCM] Compensation & Benefits Specialist (C&B)',
 N'Khối văn phòng', 'Toàn thời gian', '2026-08-04', '2026-12-31'),
(6, 6, 4, 2, N'[HÀ NAM] GIÁM SÁT CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian', '2026-08-01', '2026-08-31'),
(7, 7, 4, 3, N'[HÀ NAM] TỔ TRƯỞNG CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian', '2026-08-01', '2026-08-31'),
(8, 8, 5, 3, N'[THANH HÓA] TỔ TRƯỞNG CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian', '2026-08-01', '2026-08-31'),
(9, 9, 6, 2, N'[NAM ĐỊNH] GIÁM SÁT CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian', '2026-08-01', '2026-08-31'),
(10, 10, 7, 3, N'[HẢI DƯƠNG] TỔ TRƯỞNG CỬA HÀNG',
 N'Khối cửa hàng', 'Toàn thời gian', '2026-08-01', '2026-08-31'),
(11, 11, 8, 2, N'[Long Hậu] - Trợ Lý Kho',
 N'Khối chuỗi cung ứng', 'Toàn thời gian', '2026-08-01', '2026-09-30'),
(12, 12, 8, 1, N'[Long An] HRBP Intern',
 N'Khối văn phòng', 'Toàn thời gian', '2026-08-01', '2026-09-30');
GO

