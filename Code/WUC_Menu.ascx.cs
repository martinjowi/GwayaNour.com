using System;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class WUC_Menu : BASE_UserControl
{
    protected Basic ref_Basic;
    protected double config_Lang_ID;

        string str_retVal = "";
        string str_CatIDs = "";

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void Load_Data()
    {
        ref_Basic=((BASE_Page)this.Page).ref_Basic;
        config_Lang_ID=((BASE_Page)this.Page).config_Lang_ID;

        DataSet DS;

        #region Get Categories
        DS = ref_Basic.DBAcc.DataSetSel(@"

            SELECT  [Category_ID]
                    ,dbo.[f_Categories_ParentIDs]([Category_ID],0) as [Categories_ParentIDs] 
            FROM    [dbo].[Articles]
            WHERE   [ID]="+Basic.secureInt(Request.Params["ArticleID"])+@"

                                        ");
        if (!Basic.f_DS_isEmpty(DS))
        {
            str_CatIDs = DS.Tables[0].Rows[0][0].ToString();
            if (!Basic.isNULL(DS.Tables[0].Rows[0][1]))
                str_CatIDs += "," + DS.Tables[0].Rows[0][1].ToString();
            str_CatIDs = "," + str_CatIDs + ",";
        }
        #endregion

        #region Form Menu
        DS = ref_Basic.DBAcc.DataSetSel(@"

            SELECT      [ID]
                        ,dbo.[f_Categories_Name]([ID],"+config_Lang_ID.ToString()+@")as [Name]
                        ,[Parent_ID]
                        ,[isClickable]
            FROM        [dbo].[Categories]
            WHERE       [isActive]=1 and 
                        [isShowInMenu]=1
            ORDER BY    [Parent_ID] asc,+
                        [Order] asc     

                                        ");
        foreach (DataRow DR in DS.Tables[0].Rows)
        {
            if (str_retVal.IndexOf("<!--*" + DR["Parent_ID"].ToString() + "-->") >= 0)
            {
                str_retVal.Replace("<!--*" + DR["Parent_ID"].ToString() + "-->","<ul class='sub-menu'>"+"<!--+" + DR["Parent_ID"].ToString() + "-->"+"</ul>");
            }
            //------------------
            if (str_retVal.IndexOf("<!--+" + DR["Parent_ID"].ToString() + "-->") >= 0)
            {
                str_retVal.Replace("<!--+" + DR["Parent_ID"].ToString() + "-->", Item_HTML(DR["ID"], DR["Name"], DR["isClickable"]));
            }
        }
        #endregion

        Response.Write(str_retVal);
    }

    protected string Item_HTML(object _ID, object _Name, object _Clickable)
    {
        return @"<li id='menu-item-"+_ID.ToString()+"' class='menu-item menu-item-type-post_type menu-item-object-page "+(str_CatIDs.IndexOf(","+_ID.ToString()+",")>=0?"current_page_item":"")+"'><a "+(Basic.bool_isTrue(_Clickable)?"href='../Page/?CategoryID="+_ID.ToString()+"'":"")+">"+_Name.ToString()+"</a><!--*"+_ID.ToString()+"--></li>";
    }
}