using Microsoft.AspNetCore.Mvc;

namespace TrackingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly string _clothsFolder;

        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
            _clothsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Choths");
        }

        /// <summary>
        /// Get list of all product images
        /// </summary>
        [HttpGet("list")]
        public ActionResult GetProductList()
        {
            try
            {
                if (!Directory.Exists(_clothsFolder))
                {
                    _logger.LogWarning("Choths folder not found at: {Path}", _clothsFolder);
                    return NotFound(new { message = "Products folder not found" });
                }

                var images = Directory.GetFiles(_clothsFolder, "*.*")
                    .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || 
                               f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) || 
                               f.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                    .Select((file, index) => new
                    {
                        id = index + 1,
                        name = Path.GetFileNameWithoutExtension(file),
                        price = "Rs" + (2500 + (index * 10)).ToString("F2"),
                        image = "/api/product/image/" + Path.GetFileName(file),
                        description = "Premium quality clothing item"
                    })
                    .ToList();

                _logger.LogInformation("Found {Count} products in Choths folder", images.Count);
                return Ok(images);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product list");
                return StatusCode(500, "Error loading products");
            }
        }

        /// <summary>
        /// Get product image by filename
        /// </summary>
        [HttpGet("image/{fileName}")]
        public ActionResult GetProductImage(string fileName)
        {
            try
            {
                // Prevent directory traversal attacks
                if (fileName.Contains("..") || fileName.Contains("/") || fileName.Contains("\\"))
                {
                    return BadRequest("Invalid file name");
                }

                var filePath = Path.Combine(_clothsFolder, fileName);

                if (!System.IO.File.Exists(filePath))
                {
                    _logger.LogWarning("Product image not found: {FileName}", fileName);
                    return NotFound(new { message = "Image not found" });
                }

                var contentType = fileName.EndsWith(".png") ? "image/png" : "image/jpeg";
                var fileBytes = System.IO.File.ReadAllBytes(filePath);

                _logger.LogInformation("Serving product image: {FileName}", fileName);
                return File(fileBytes, contentType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error serving product image: {FileName}", fileName);
                return StatusCode(500, "Error loading image");
            }
        }
    }
}
