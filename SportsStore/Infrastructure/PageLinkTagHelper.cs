using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using SportsStore.Models.ViewModels;
namespace SportsStore.Infrastructure
{
    // This TagHelper will run ONLY on <div> elements that contain the attribute page-model="...".
    [HtmlTargetElement("div", Attributes = "page-model")]
    public class PageLinkTagHelper(IUrlHelperFactory helperFactory) : TagHelper
    {
        //Creating Url helpers during HTML generation
        private readonly IUrlHelperFactory urlHelperFactory = helperFactory;

        //[ViewContext] tells ASP.NET to pass information about the current request, route, and view.
        [ViewContext]
        //[HtmlAttributeNotBound] means you cannot set this manually from HTML; it’s filled automatically.
        [HtmlAttributeNotBound]
        public ViewContext? ViewContext { get; set; }
        public PagingInfo? PageModel { get; set; }
        //The MVC action used to generate page links (e.g., “Index”).
        public string? PageAction { get; set; }

        
        //This allows HTML attributes like: page-url-category="Soccer" or page-url-sort="price"
        // to automatically populate the PageUrlValues dictionary as: "category" : "Soccer"
        [HtmlAttributeName (DictionaryAttributePrefix = "page-url-")]
        public Dictionary<string, object> PageUrlValues {get; set;} = [];

        // CSS fields
        public bool PageClassesEnabled { get; set; } = false;
        public string PageClass { get; set; } = String.Empty;
        public string PageClassNormal { get; set; } = String.Empty;
        public string PageClassSelected { get; set; } = String.Empty;
        public override void Process(TagHelperContext context,
        TagHelperOutput output)
        {
            if (ViewContext != null && PageModel != null)
            {
                IUrlHelper urlHelper
                    = urlHelperFactory.GetUrlHelper(ViewContext);
                TagBuilder result = new("div");
                for (int i = 1; i <= PageModel.TotalPages; i++)
                {
                    TagBuilder tag = new("a");
                    PageUrlValues["productPage"] = i;
                    tag.Attributes["href"] = urlHelper.Action(PageAction,
                        PageUrlValues);

                    if (PageClassesEnabled)
                    {
                        tag.AddCssClass(PageClass);
                        tag.AddCssClass(i == PageModel.CurrentPage 
                            ? PageClassSelected : PageClassNormal);
                    }

                    tag.InnerHtml.Append(i.ToString());
                    result.InnerHtml.AppendHtml(tag);
                }
                output.Content.AppendHtml(result.InnerHtml);
            }
        }
    }
}