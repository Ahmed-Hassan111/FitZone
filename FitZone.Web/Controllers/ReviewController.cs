using FitZone.Application.Interfaces;
using FitZone.Domain.Entities;
using FitZone.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace FitZone.Web.Controllers
{
    public class ReviewController : Controller
    {
        private readonly IProductService _productService;
        private readonly IUnitOfWork _unitOfWork;

        public ReviewController(IProductService productService, IUnitOfWork unitOfWork)
        {
            _productService = productService;
            _unitOfWork = unitOfWork;
        }

        // GET: Review/Create/5
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create(int productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
            {
                return NotFound();
            }

            var reviewViewModel = new ReviewViewModel
            {
                ProductId = productId
            };

            return View(reviewViewModel);
        }

        // POST: Review/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewViewModel reviewViewModel)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirst("sub")?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("Details", "Product", new { id = reviewViewModel.ProductId }) });
                }

                var product = await _productService.GetProductByIdAsync(reviewViewModel.ProductId);
                if (product == null)
                {
                    return NotFound();
                }

                // Check if user already reviewed this product
                var existingReview = await _unitOfWork.ReviewRepository.FindAsync(r => r.ProductId == reviewViewModel.ProductId && r.UserId == userId);
                if (existingReview != null)
                {
                    ModelState.AddModelError("", "لقد قمت بتقييم هذا المنتج من قبل");
                    return View(reviewViewModel);
                }

                var review = new Review
                {
                    ProductId = reviewViewModel.ProductId,
                    UserId = userId,
                    Rating = reviewViewModel.Rating,
                    Comment = reviewViewModel.Comment,
                    CreatedAt = DateTime.Now
                };

                await _unitOfWork.ReviewRepository.AddAsync(review);
                await _unitOfWork.CompleteAsync();

                TempData["Success"] = "تم إضافة تقييمك بنجاح";
                return RedirectToAction("Details", "Product", new { id = reviewViewModel.ProductId });
            }

            return View(reviewViewModel);
        }

        // GET: Review/Edit/5
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var review = await _unitOfWork.ReviewRepository.GetByIdAsync(id);
            if (review == null || review.UserId != userId)
            {
                return NotFound();
            }

            var reviewViewModel = new ReviewViewModel
            {
                Id = review.Id,
                ProductId = review.ProductId,
                UserId = review.UserId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };

            return View(reviewViewModel);
        }

        // POST: Review/Edit/5
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ReviewViewModel reviewViewModel)
        {
            if (id != reviewViewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var userId = User.FindFirst("sub")?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return RedirectToAction("Login", "Account");
                }

                var review = await _unitOfWork.ReviewRepository.GetByIdAsync(id);
                if (review == null || review.UserId != userId)
                {
                    return NotFound();
                }

                review.Rating = reviewViewModel.Rating;
                review.Comment = reviewViewModel.Comment;

                _unitOfWork.ReviewRepository.Update(review);
                await _unitOfWork.CompleteAsync();

                TempData["Success"] = "تم تحديث تقييمك بنجاح";
                return RedirectToAction("Details", "Product", new { id = review.ProductId });
            }

            return View(reviewViewModel);
        }

        // GET: Review/Delete/5
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var review = await _unitOfWork.ReviewRepository.GetByIdAsync(id);
            if (review == null || review.UserId != userId)
            {
                return NotFound();
            }

            var reviewViewModel = new ReviewViewModel
            {
                Id = review.Id,
                ProductId = review.ProductId,
                UserId = review.UserId,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };

            return View(reviewViewModel);
        }

        // POST: Review/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirst("sub")?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var review = await _unitOfWork.ReviewRepository.GetByIdAsync(id);
            if (review == null || review.UserId != userId)
            {
                return NotFound();
            }

            int productId = review.ProductId;

            await _unitOfWork.ReviewRepository.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            TempData["Success"] = "تم حذف تقييمك بنجاح";
            return RedirectToAction("Details", "Product", new { id = productId });
        }
    }
}