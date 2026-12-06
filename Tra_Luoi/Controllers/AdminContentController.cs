
using System;
using System.Linq;
using System.Collections.Generic;
using System.Data.Entity;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Tra_Luoi.Models;

namespace Tra_Luoi.Controllers
{
    public class AdminContentController : Controller
    {
        private readonly Tra_LuoiDBContext db = new Tra_LuoiDBContext();

        // ==========================================
        // QUẢN LÝ TIN TỨC & KHUYẾN MÃI
        // ==========================================

        public ActionResult Promotions()
        {
            ViewBag.PageName = "Tin tức & Khuyến mãi";
            ViewBag.Title = "Tin tức & Khuyến mãi";

            return View("~/Views/AdminContent/Promotions.cshtml");
        }

        [HttpGet]
        public ActionResult LoadPromotions(string search, string type, int page = 1)
        {
            int pageSize = 10;
            var query = db.NewPromotions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    x.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(x => x.Type == type);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var data = query
                .OrderBy(x => x.NewPromotion_Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.Type = type;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;

            return PartialView("~/Views/AdminContent/_PromotionList.cshtml", data);
        }

        [HttpGet]
        public ActionResult GetPromotionTypes()
        {
            var types = db.NewPromotions
                .Where(x => x.Type != null && x.Type != "")
                .Select(x => x.Type)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return Json(types, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult PromotionForm(string id)
        {
            NewPromotion promotion;
            Detail_News detail = null;

            if (string.IsNullOrWhiteSpace(id))
            {
                promotion = new NewPromotion();
            }
            else
            {
                promotion = db.NewPromotions
                    .FirstOrDefault(x => x.NewPromotion_Id == id);

                if (promotion == null)
                    return HttpNotFound();

                detail = db.Detail_News
                    .FirstOrDefault(x => x.NewPromotion_Id == id);
            }

            ViewBag.DetailNews = detail;

            return PartialView("~/Views/AdminContent/_PromotionForm.cshtml", promotion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SavePromotion(
            string id,
            string image,
            string title,
            string description,
            string type,
            string content,
            DateTime? createdAt)
        {
            title = (title ?? "").Trim();
            image = (image ?? "").Trim();
            description = (description ?? "").Trim();
            type = (type ?? "").Trim();
            content = (content ?? "").Trim();

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(type) ||
                string.IsNullOrWhiteSpace(content))
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng nhập tiêu đề, loại và nội dung chi tiết."
                });
            }

            bool isEdit = !string.IsNullOrWhiteSpace(id);
            NewPromotion promotion;

            if (isEdit)
            {
                promotion = db.NewPromotions
                    .FirstOrDefault(x => x.NewPromotion_Id == id);

                if (promotion == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy khuyến mãi cần chỉnh sửa."
                    });
                }
            }
            else
            {
                promotion = new NewPromotion();
                promotion.NewPromotion_Id = GeneratePromotionId();
                db.NewPromotions.Add(promotion);
            }

            promotion.Image_NewPromotion = image;
            promotion.Title = title;
            promotion.Description = description;
            promotion.Type = type;

            Detail_News detail = db.Detail_News
                .FirstOrDefault(x => x.NewPromotion_Id == promotion.NewPromotion_Id);

            if (detail == null)
            {
                detail = new Detail_News();
                detail.Detail_News_ID = GenerateDetailNewsId();
                detail.NewPromotion_Id = promotion.NewPromotion_Id;
                db.Detail_News.Add(detail);
            }

            detail.Content = content;
            detail.Created_At = createdAt ?? DateTime.Today;

            try
            {
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = isEdit
                        ? "Cập nhật khuyến mãi thành công."
                        : "Thêm khuyến mãi thành công."
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể lưu dữ liệu. Vui lòng kiểm tra lại thông tin và database."
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePromotion(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return Json(new
                {
                    success = false,
                    message = "Mã khuyến mãi không hợp lệ."
                });
            }

            var promotion = db.NewPromotions
                .FirstOrDefault(x => x.NewPromotion_Id == id);

            if (promotion == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy khuyến mãi."
                });
            }

            bool hasDetail = db.Detail_News
                .Any(x => x.NewPromotion_Id == id);

            if (hasDetail)
            {
                return Json(new
                {
                    success = false,
                    message = "Khuyến mãi đang có bài viết chi tiết. Không thể xóa."
                });
            }

            try
            {
                db.NewPromotions.Remove(promotion);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Xóa khuyến mãi thành công."
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể xóa dữ liệu. Vui lòng kiểm tra lại."
                });
            }
        }

        private string GeneratePromotionId()
        {
            var ids = db.NewPromotions
                .Select(x => x.NewPromotion_Id)
                .ToList();

            int max = 0;

            foreach (string value in ids)
            {
                int number;

                if (int.TryParse((value ?? "").Trim(), out number))
                    max = Math.Max(max, number);
            }

            return (max + 1).ToString("D3");
        }

        private string GenerateDetailNewsId()
        {
            var ids = db.Detail_News
                .Select(x => x.Detail_News_ID)
                .ToList();

            int max = 0;

            foreach (string value in ids)
            {
                string code = (value ?? "").Trim();

                if (code.StartsWith("DNEWS") && code.Length > 5)
                {
                    int number;

                    if (int.TryParse(code.Substring(5), out number))
                        max = Math.Max(max, number);
                }
            }

            return "DNEWS" + (max + 1).ToString("D2");
        }

        // ==========================================
        // QUẢN LÝ FAQ
        // ==========================================

        public ActionResult FAQs()
        {
            ViewBag.PageName = "Quản lý FAQ";
            ViewBag.Title = "Quản lý FAQ";

            return View("~/Views/AdminContent/FAQs.cshtml");
        }

        [HttpGet]
        public ActionResult LoadFAQs(string search, string categoryId, int page = 1)
        {
            int pageSize = 10;

            var query = db.FAQs
                .Include(x => x.FAQ_Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    x.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(categoryId))
                query = query.Where(x => x.CategoryID == categoryId);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var data = query
                .OrderBy(x => x.FAQ_Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;

            return PartialView("~/Views/AdminContent/_FAQList.cshtml", data);
        }

        [HttpGet]
        public ActionResult GetFAQCategories()
        {
            var categories = db.FAQ_Category
                .OrderBy(x => x.CategoryName)
                .Select(x => new
                {
                    Id = x.CategoryID,
                    Name = x.CategoryName
                })
                .ToList();

            return Json(categories, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult FAQForm(string id)
        {
            FAQ faq;

            if (string.IsNullOrWhiteSpace(id))
            {
                faq = new FAQ();
            }
            else
            {
                faq = db.FAQs.FirstOrDefault(x => x.FAQ_Id == id);

                if (faq == null)
                    return HttpNotFound();
            }

            ViewBag.Categories = db.FAQ_Category
                .OrderBy(x => x.CategoryName)
                .ToList();

            return PartialView("~/Views/AdminContent/_FAQForm.cshtml", faq);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveFAQ(
            string id,
            string title,
            string description,
            string categoryId)
        {
            title = (title ?? "").Trim();
            description = (description ?? "").Trim();
            categoryId = (categoryId ?? "").Trim();

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(categoryId))
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng nhập đầy đủ tiêu đề, mô tả và danh mục."
                });
            }

            bool categoryExists = db.FAQ_Category
                .Any(x => x.CategoryID == categoryId);

            if (!categoryExists)
            {
                return Json(new
                {
                    success = false,
                    message = "Danh mục FAQ không tồn tại."
                });
            }

            bool isEdit = !string.IsNullOrWhiteSpace(id);
            FAQ faq;

            if (isEdit)
            {
                faq = db.FAQs.FirstOrDefault(x => x.FAQ_Id == id);

                if (faq == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy câu hỏi cần chỉnh sửa."
                    });
                }
            }
            else
            {
                faq = new FAQ();
                faq.FAQ_Id = GenerateFAQId();
                db.FAQs.Add(faq);
            }

            faq.Title = title;
            faq.Description = description;
            faq.CategoryID = categoryId;

            try
            {
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = isEdit
                        ? "Cập nhật câu hỏi thành công."
                        : "Thêm câu hỏi thành công."
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể lưu FAQ. Vui lòng kiểm tra lại dữ liệu và database."
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteFAQ(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return Json(new
                {
                    success = false,
                    message = "Mã FAQ không hợp lệ."
                });
            }

            var faq = db.FAQs.FirstOrDefault(x => x.FAQ_Id == id);

            if (faq == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy câu hỏi cần xóa."
                });
            }

            try
            {
                db.FAQs.Remove(faq);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Xóa câu hỏi thành công."
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể xóa câu hỏi. Vui lòng kiểm tra lại."
                });
            }
        }

        private string GenerateFAQId()
        {
            var ids = db.FAQs
                .Select(x => x.FAQ_Id)
                .ToList();

            int max = 0;

            foreach (string value in ids)
            {
                string code = (value ?? "").Trim();

                if (code.StartsWith("FAQ") && code.Length > 3)
                {
                    int number;

                    if (int.TryParse(code.Substring(3), out number))
                        max = Math.Max(max, number);
                }
            }

            return "FAQ" + (max + 1).ToString("D2");
        }

        // ==========================================
        // QUẢN LÝ TUYỂN DỤNG
        // ==========================================

        public ActionResult Recruitment()
        {
            ViewBag.PageName = "Quản lý tuyển dụng";
            ViewBag.Title = "Quản lý tuyển dụng";

            return View("~/Views/AdminContent/Recruitment.cshtml");
        }

        [HttpGet]
        public ActionResult LoadRecruitments(string search, string status, int page = 1)
        {
            int pageSize = 10;

            var query = db.Jobs
                .Include(x => x.Job_Stores.Select(s => s.Store))
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    x.Title.Contains(search) ||
                    x.Category.Contains(search) ||
                    x.Description.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(x => x.Status == status);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var data = query
                .OrderByDescending(x => x.Created_At)
                .ThenByDescending(x => x.Job_id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;

            return PartialView("~/Views/AdminContent/_RecruitmentList.cshtml", data);
        }

        [HttpGet]
        public ActionResult GetRecruitmentStatuses()
        {
            var statuses = db.Jobs
                .Where(x => x.Status != null && x.Status != "")
                .Select(x => x.Status)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return Json(statuses, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetRecruitmentStores()
        {
            var stores = db.Stores
                .OrderBy(x => x.City)
                .ThenBy(x => x.District)
                .ThenBy(x => x.Store_Name)
                .Select(x => new
                {
                    Id = x.Store_ID,
                    Code = x.Store_Code,
                    Name = x.Store_Name,
                    City = x.City,
                    District = x.District,
                    Address = x.Address
                })
                .ToList();

            return Json(stores, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult RecruitmentForm(int? id)
        {
            Job job;

            if (id == null)
            {
                job = new Job();
                ViewBag.SelectedStores = new List<Job_Stores>();
            }
            else
            {
                job = db.Jobs
                    .Include(x => x.Job_Stores)
                    .FirstOrDefault(x => x.Job_id == id.Value);

                if (job == null)
                    return HttpNotFound();

                ViewBag.SelectedStores = job.Job_Stores.ToList();
            }

            ViewBag.Stores = db.Stores
                .OrderBy(x => x.Store_Name)
                .ToList();

            return PartialView("~/Views/AdminContent/_RecruitmentForm.cshtml", job);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveRecruitment(
            int? id,
            string title,
            string category,
            string employmentType,
            decimal? salaryMin,
            decimal? salaryMax,
            string salaryUnit,
            string description,
            string requirements,
            string benefits,
            string status,
            string storesJson)
        {
            title = (title ?? "").Trim();
            category = (category ?? "").Trim();
            employmentType = (employmentType ?? "").Trim();
            salaryUnit = (salaryUnit ?? "").Trim();
            description = (description ?? "").Trim();
            requirements = (requirements ?? "").Trim();
            benefits = (benefits ?? "").Trim();
            status = (status ?? "").Trim();

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(employmentType) ||
                string.IsNullOrWhiteSpace(salaryUnit) ||
                string.IsNullOrWhiteSpace(status))
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng nhập đầy đủ thông tin tuyển dụng."
                });
            }

            if (!salaryMin.HasValue || !salaryMax.HasValue ||
                salaryMin.Value < 0 || salaryMax.Value < salaryMin.Value)
            {
                return Json(new
                {
                    success = false,
                    message = "Mức lương không hợp lệ."
                });
            }

            List<RecruitmentStoreInput> selectedStores;

            try
            {
                selectedStores = new JavaScriptSerializer()
                    .Deserialize<List<RecruitmentStoreInput>>(storesJson ?? "");
            }
            catch
            {
                return Json(new
                {
                    success = false,
                    message = "Dữ liệu cửa hàng không hợp lệ."
                });
            }

            if (selectedStores == null || selectedStores.Count == 0)
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng chọn ít nhất một cửa hàng tuyển dụng."
                });
            }

            if (selectedStores.Any(x => x.Store_ID <= 0 || x.Headcount <= 0))
            {
                return Json(new
                {
                    success = false,
                    message = "Cửa hàng và số lượng tuyển phải hợp lệ."
                });
            }

            if (selectedStores.GroupBy(x => x.Store_ID).Any(g => g.Count() > 1))
            {
                return Json(new
                {
                    success = false,
                    message = "Không được chọn trùng cửa hàng."
                });
            }

            foreach (var item in selectedStores)
            {
                DateTime deadline;

                if (string.IsNullOrWhiteSpace(item.Application_Deadline) ||
                    !DateTime.TryParse(item.Application_Deadline, out deadline))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Vui lòng nhập hạn nộp hồ sơ hợp lệ cho từng cửa hàng."
                    });
                }
            }

            var selectedStoreIds = selectedStores
                .Select(x => x.Store_ID)
                .ToList();

            int existingStores = db.Stores
                .Count(x => selectedStoreIds.Contains(x.Store_ID));

            if (existingStores != selectedStoreIds.Distinct().Count())
            {
                return Json(new
                {
                    success = false,
                    message = "Có cửa hàng không tồn tại trong database."
                });
            }

            bool isEdit = id.HasValue;
            Job job;

            if (isEdit)
            {
                job = db.Jobs
                    .Include(x => x.Job_Stores)
                    .FirstOrDefault(x => x.Job_id == id.Value);

                if (job == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy tin tuyển dụng cần chỉnh sửa."
                    });
                }
            }
            else
            {
                job = new Job();
                job.Created_At = DateTime.Now;
                db.Jobs.Add(job);
            }

            job.Title = title;
            job.Category = category;
            job.Employment_Type = employmentType;
            job.Salary_min = salaryMin.Value;
            job.Salary_max = salaryMax.Value;
            job.Salary_Unit = salaryUnit;
            job.Description = description;
            job.Requirements = requirements;
            job.Benefits = benefits;
            job.Status = status;

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    db.SaveChanges();

                    if (isEdit && job.Job_Stores.Any())
                    {
                        db.Job_Stores.RemoveRange(job.Job_Stores.ToList());
                        db.SaveChanges();
                    }

                    foreach (var item in selectedStores)
                    {
                        DateTime deadline;
                        DateTime.TryParse(item.Application_Deadline, out deadline);

                        var jobStore = new Job_Stores
                        {
                            Job_Store_ID = GenerateJobStoreId(),
                            Job_ID = job.Job_id,
                            Store_ID = item.Store_ID,
                            Headcount = item.Headcount,
                            Title = job.Title,
                            Category = job.Category,
                            Employment_Type = job.Employment_Type,
                            Created_At = DateTime.Now,
                            Application_Deadline = deadline
                        };

                        db.Job_Stores.Add(jobStore);
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    return Json(new
                    {
                        success = true,
                        message = isEdit
                            ? "Cập nhật tin tuyển dụng thành công."
                            : "Thêm tin tuyển dụng thành công."
                    });
                }
                catch (Exception)
                {
                    transaction.Rollback();

                    return Json(new
                    {
                        success = false,
                        message = "Không thể lưu tin tuyển dụng. Vui lòng kiểm tra lại dữ liệu và database."
                    });
                }
            }
        }

        private int GenerateJobStoreId()
        {
            return db.Job_Stores.Any()
                ? db.Job_Stores.Max(x => x.Job_Store_ID) + 1
                : 1;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteRecruitment(int id)
        {
            var job = db.Jobs
                .Include(x => x.Job_Stores)
                .Include(x => x.Applications)
                .FirstOrDefault(x => x.Job_id == id);

            if (job == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy tin tuyển dụng."
                });
            }

            if (job.Applications != null && job.Applications.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Tin tuyển dụng đã có hồ sơ ứng tuyển nên không thể xóa."
                });
            }

            try
            {
                if (job.Job_Stores != null && job.Job_Stores.Any())
                    db.Job_Stores.RemoveRange(job.Job_Stores.ToList());

                db.Jobs.Remove(job);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Xóa tin tuyển dụng thành công."
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể xóa tin tuyển dụng. Vui lòng kiểm tra dữ liệu liên quan."
                });
            }
        }

        private class RecruitmentStoreInput
        {
            public int Store_ID { get; set; }
            public int Headcount { get; set; }
            public string Application_Deadline { get; set; }
        }

        // ==========================================
        // QUẢN LÝ CỬA HÀNG
        // ==========================================

        public ActionResult Stores()
        {
            ViewBag.PageName = "Quản lý cửa hàng";
            ViewBag.Title = "Quản lý cửa hàng";

            return View("~/Views/AdminContent/Stores.cshtml");
        }

        [HttpGet]
        public ActionResult LoadStores(
            string search,
            string city,
            string locationType,
            int page = 1)
        {
            int pageSize = 10;
            var query = db.Stores.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(x =>
                    (x.Store_Code != null && x.Store_Code.Contains(search)) ||
                    (x.Store_Name != null && x.Store_Name.Contains(search)) ||
                    (x.Address != null && x.Address.Contains(search)) ||
                    (x.City != null && x.City.Contains(search)) ||
                    (x.District != null && x.District.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(x => x.City == city);

            if (!string.IsNullOrWhiteSpace(locationType))
                query = query.Where(x => x.Location_Type == locationType);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            page = Math.Max(1, page);
            page = totalPages > 0 ? Math.Min(page, totalPages) : 1;

            var data = query
                .OrderBy(x => x.Store_ID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;

            return PartialView("~/Views/AdminContent/_StoreList.cshtml", data);
        }

        [HttpGet]
        public ActionResult GetStoreFilters()
        {
            var cities = db.Stores
                .Where(x => x.City != null && x.City != "")
                .Select(x => x.City)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var locationTypes = db.Stores
                .Where(x => x.Location_Type != null && x.Location_Type != "")
                .Select(x => x.Location_Type)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return Json(new
            {
                cities = cities,
                locationTypes = locationTypes
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult StoreForm(int? id)
        {
            Store store;

            if (id == null)
            {
                store = new Store();
            }
            else
            {
                store = db.Stores
                    .FirstOrDefault(x => x.Store_ID == id.Value);

                if (store == null)
                    return HttpNotFound();
            }

            return PartialView("~/Views/AdminContent/_StoreForm.cshtml", store);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveStore(
            int? id,
            string storeCode,
            string storeName,
            string locationType,
            string city,
            string district,
            string address,
            string hotline,
            string openingHours,
            string closedHours)
        {
            storeCode = (storeCode ?? "").Trim();
            storeName = (storeName ?? "").Trim();
            locationType = (locationType ?? "").Trim();
            city = (city ?? "").Trim();
            district = (district ?? "").Trim();
            address = (address ?? "").Trim();
            hotline = (hotline ?? "").Trim();
            openingHours = (openingHours ?? "").Trim();
            closedHours = (closedHours ?? "").Trim();

            if (string.IsNullOrWhiteSpace(storeCode) ||
                string.IsNullOrWhiteSpace(storeName) ||
                string.IsNullOrWhiteSpace(locationType) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(address))
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng nhập đầy đủ mã, tên, loại cửa hàng, thành phố và địa chỉ."
                });
            }

            bool duplicateCode = db.Stores.Any(x =>
                x.Store_Code == storeCode &&
                (!id.HasValue || x.Store_ID != id.Value));

            if (duplicateCode)
            {
                return Json(new
                {
                    success = false,
                    message = "Mã cửa hàng đã tồn tại."
                });
            }

            TimeSpan? opening = null;
            TimeSpan? closing = null;

            if (!string.IsNullOrWhiteSpace(openingHours))
            {
                TimeSpan parsed;

                if (!TimeSpan.TryParse(openingHours, out parsed))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Giờ mở cửa không hợp lệ."
                    });
                }

                opening = parsed;
            }

            if (!string.IsNullOrWhiteSpace(closedHours))
            {
                TimeSpan parsed;

                if (!TimeSpan.TryParse(closedHours, out parsed))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Giờ đóng cửa không hợp lệ."
                    });
                }

                closing = parsed;
            }

            bool isEdit = id.HasValue;
            Store store;

            if (isEdit)
            {
                store = db.Stores
                    .FirstOrDefault(x => x.Store_ID == id.Value);

                if (store == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Không tìm thấy cửa hàng cần chỉnh sửa."
                    });
                }
            }
            else
            {
                store = new Store();

                store.Store_ID = db.Stores.Any()
                    ? db.Stores.Max(x => x.Store_ID) + 1
                    : 1;

                db.Stores.Add(store);
            }

            store.Store_Code = storeCode;
            store.Store_Name = storeName;
            store.Location_Type = locationType;
            store.City = city;
            store.District = district;
            store.Address = address;
            store.Hotline = hotline;
            store.Opening_Hours = opening;
            store.Closed_Hours = closing;

            try
            {
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = isEdit
                        ? "Cập nhật cửa hàng thành công."
                        : "Thêm cửa hàng thành công."
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể lưu cửa hàng. Vui lòng kiểm tra lại dữ liệu và database."
                });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteStore(int id)
        {
            var store = db.Stores
                .Include(x => x.Applications)
                .Include(x => x.Job_Stores)
                .FirstOrDefault(x => x.Store_ID == id);

            if (store == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy cửa hàng."
                });
            }

            if (store.Applications != null && store.Applications.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Cửa hàng đã có hồ sơ ứng tuyển liên kết nên không thể xóa."
                });
            }

            if (store.Job_Stores != null && store.Job_Stores.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Cửa hàng đang được liên kết với tin tuyển dụng. Vui lòng xử lý liên kết trước khi xóa."
                });
            }

            try
            {
                db.Stores.Remove(store);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Xóa cửa hàng thành công."
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Không thể xóa cửa hàng. Vui lòng kiểm tra dữ liệu liên quan."
                });
            }
        }

        // ==========================================
        // GIẢI PHÓNG DATABASE
        // ==========================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
