using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TZLProductCategory.Database.AppDbContext;

namespace TZLBatch3.ProductCategory.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductCategoryController : ControllerBase
{
    private readonly AppDbContext _db;
    
    public ProductCategoryController()
    {
        _db = new AppDbContext();
    }
    [HttpGet]
    public IActionResult GetProductCategories()
    {
        var lst = _db.TblProductCategories
            .OrderByDescending(x=>x.ProductCategoryId)
            .ToList();
        return Ok(lst);
    }
    [HttpGet("{id}")]
    public IActionResult GetProductCategory(int id)
    {
        var item = _db.TblProductCategories
            .Where(x => x.DeleteFlag == false)
            .FirstOrDefault(x => x.ProductCategoryId == id);
        if (item == null)
        {
            return NotFound();
        }
        return Ok(item);
    }

    [HttpPost]
    public IActionResult CreateProdcutCategory(ProductCategoryRequestDto request)
    {
        var item = new TblProductCategory
        {
            ProductCategoryCode = request.ProductCategoryCode,
            ProductCategoryName = request.ProductCategoryName
        };
        
        _db.SaveChanges();
        return Ok(item);
    }
    [HttpPut("{id}")]
    public IActionResult UpdateProductCategory(int id, UpdateProductCategoryRequestDto request)
    {
        var item = _db.TblProductCategories.FirstOrDefault(x => x.ProductCategoryId == id);
        if (item == null)
        {
            return NotFound();
        }
        _db.SaveChanges();
        return Ok(item);
    }
    [HttpPatch("{id}")]
    public IActionResult PatchProductCategory(int id, UpdateProductCategoryRequestDto request)
    {
        var item = _db.TblProductCategories.FirstOrDefault(x => x.ProductCategoryId == id);
        if (item == null)
        {
            return NotFound();
        }
        if (!string.IsNullOrEmpty(request.ProductCategoryCode))
        {
            item.ProductCategoryCode = request.ProductCategoryCode;
        }
        if (!string.IsNullOrEmpty(request.ProductCategoryName))
        {
            item.ProductCategoryName = request.ProductCategoryName;
        }
        _db.SaveChanges();
        return Ok(item);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteProductCategory(int id)
    {
        var item = _db.TblProductCategories.FirstOrDefault(x => x.ProductCategoryId == id);
        if (item == null)
        {
            return NotFound("Product Category Not Found");
        }
        item.DeleteFlag = true;

        _db.SaveChanges();
        return NoContent();
    }
}
public class ProductCategoryRequestDto
{
    public string ProductCategoryCode { get; set; } 
    public string ProductCategoryName { get; set; }
}

public class UpdateProductCategoryRequestDto
{
    public string ProductCategoryCode { get; set; } 
    public string ProductCategoryName { get; set; }
}

public class  ProductCategoryPatchRequestDto
{
    public string ?ProductCategoryCode { get; set; }
    public string ?ProductCategoryName { get; set; }
}