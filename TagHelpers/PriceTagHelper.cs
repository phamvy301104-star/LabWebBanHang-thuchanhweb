using WebBanHang.Helpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace WebBanHang.TagHelpers;

[HtmlTargetElement("price")]
public class PriceTagHelper : TagHelper
{
    public decimal Value { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", "text-danger fw-bold");
        output.Content.SetContent(Value.ToVnd());
    }
}
