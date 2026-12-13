<%@ Control Language="C#" AutoEventWireup="true" CodeFile="../Code/WUC_navBottom_Article.ascx.cs" Inherits="WUC_navBottom_Article" %>

<ul>
    <% 
        if (!Basic.f_DS_isEmpty(DS, 0))
        {
    %>
    <li>
		<a href='<%= Basic_Common.ArticleLink(DS.Tables[0].Rows[0]["ID"],DS.Tables[0].Rows[0]["isShowInMaster"]) %>' class="rn ajax">
            <span>التالي - <%= DS.Tables[0].Rows[0]["Title"].ToString()%></span> 
            <i class="fal fa-long-arrow-right"></i>
        </a>
        <div class="content-nav-media">
            <div class="bg" data-bg='/Photos/Articles/<%= DS.Tables[0].Rows[0]["ID"].ToString() %>/image/M.<%= DS.Tables[0].Rows[0]["Image_ext"].ToString() %>' style='background-image: url(&quot;/Photos/Articles/<%= DS.Tables[0].Rows[0]["ID"].ToString() %>/image/M.<%= DS.Tables[0].Rows[0]["Image_ext"].ToString() %>&quot;);'></div>
        </div>
	</li>
    <% 
        }
    %>
    <% 
        if (!Basic.f_DS_isEmpty(DS, 1))
        {
    %>
    <li>
		<a href='<%= Basic_Common.ArticleLink(DS.Tables[1].Rows[0]["ID"],DS.Tables[1].Rows[0]["isShowInMaster"]) %>' class="ln ajax">
            <i class="fal fa-long-arrow-left"></i>
            <span>السابق - <%= DS.Tables[1].Rows[0]["Title"].ToString()%></span>
        </a>
        <div class="content-nav-media">
            <div class="bg" data-bg='/Photos/Articles/<%= DS.Tables[1].Rows[0]["ID"].ToString() %>/image/M.<%= DS.Tables[1].Rows[0]["Image_ext"].ToString() %>' style='background-image: url(&quot;/Photos/Articles/<%= DS.Tables[1].Rows[0]["ID"].ToString() %>/image/M.<%= DS.Tables[1].Rows[0]["Image_ext"].ToString() %>&quot;);'></div>
        </div>
	</li>
    <% 
        }
    %>
</ul>