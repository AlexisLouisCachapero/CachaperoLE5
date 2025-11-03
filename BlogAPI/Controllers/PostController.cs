using BlogDataLibrary.Data;
using BlogDataLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace BlogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly ISqlData _db;

        public PostController(ISqlData db)
        {
            _db = db;
        }


        [AllowAnonymous]
        [HttpGet("ListPosts")]
        public ActionResult ListPosts()
        {
            try
            {
                List<ListPostModel> posts = _db.ListPosts();
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpGet("ShowPostDetails/{id}")]
        public ActionResult ShowPostDetails(int id)
        {
            try
            {
                ListPostModel post = _db.ShowPostDetails(id);

                if (post == null)
                {
                    return NotFound($"Post with ID {id} not found.");
                }

                return Ok(post);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [Authorize]
        [HttpPost("add")]
        public ActionResult AddPost([FromBody] PostForm form)
        {
            try
            {
                PostModel post = new PostModel
                {
                    Title = form.Title,
                    Body = form.Body,
                    DateCreated = DateTime.Now,
                    UserId = GetCurrentUserId()
                };

                _db.AddPost(post);
                return Ok("Post created.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating post: {ex.Message}");
            }
        }
         

        private int GetCurrentUserId()
        {
            ClaimsIdentity identity = HttpContext.User.Identity as ClaimsIdentity;

            if (identity != null)
            {
                var userClaims = identity.Claims;
                string id = userClaims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;

                if (id != null)
                {
                    return Convert.ToInt32(id);
                }
            }

            return 0;
        }
    }
}

