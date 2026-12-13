using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

/// <summary>
/// Summary description for BASE_AdminPage
/// </summary>
public class BASE_AdminPage : System.Web.UI.Page
{
    public Basic ref_Basic;
    public Basic_Admin ref_Basic_Admin;

    public object config_AdminID = 0;
    public object config_AdminOnAt = null;
    public string config_Admin_Name = "";
    public string config_Admin_OrganizationID = null;
    public int config_Admin_Level = -1;
    public double config_Admin_TimeCorrection = 0;
    public double config_Module_ID = 0;
    public double config_Lang_ID = 2;
    public string config_Lang_Symb = "ar";
    public double config_Country_ID = 1;

    public bool[] config_AdminsPrivileges = new bool[50];
    public bool[] config_AdminsCategories;

    public BASE_AdminPage()
    {
    }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    public void Page_PreLoad(object sender, EventArgs e)
    {
        ref_Basic=new Basic();
        ref_Basic_Admin = new Basic_Admin(ref_Basic);
        DataSet DS;
        //if (Session["Admin_ID"] == null)
        //{
        //    Response.Redirect("./?retURL="+Server.UrlEncode(Request.RawUrl));
        //}
        if (!ref_Basic_Admin.f_isLoggedIn()
            && Request.RawUrl.ToLower().IndexOf("/login/") < 0
            && Request.RawUrl.ToLower().IndexOf("/register/") < 0)
        {
            Response.Redirect("../Login/?retURL=" + Server.UrlEncode(Request.RawUrl));
        }

        //-------------------------------------------------------------------------------------------
        
        if (ref_Basic_Admin.f_isLoggedIn())
        {
            config_AdminID = ref_Basic_Admin.config_Admin_ID;
            config_Admin_Name = ref_Basic_Admin.config_Admin_Name;
            config_Admin_OrganizationID = ref_Basic_Admin.config_Admin_OrganizationID;
            config_Admin_TimeCorrection = ref_Basic_Admin.config_Admin_TimeCorrection;
            config_AdminsPrivileges = ref_Basic_Admin.config_Admin_Privileges;
            config_AdminsCategories = ref_Basic_Admin.config_Admin_Categories;

            #region Validate page for logged admin
            if (Request.RawUrl.ToLower().IndexOf("/login/") > 0
                || Request.RawUrl.ToLower().IndexOf("/change-login/") > 0
                || Request.RawUrl.ToLower().IndexOf("/home/") > 0)
            {
            }
            else if (Request.RawUrl.ToLower().IndexOf("/-articles-select/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[5])
                    && !Basic.bool_isTrue(config_AdminsPrivileges[8]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/admins/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[1]))
                    f_GoTo_Back(null);
            }
            if (Request.RawUrl.ToLower().IndexOf("/articles/") > 0)
            {
                if (Request.RawUrl.ToLower().IndexOf("/edit.aspx") > 0)
                {
                    if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                        f_GoTo_Back(null);
                }
                else
                {
                    if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                        f_GoTo_Back(null);
                }

                #region Deep Validation
                if (!string.IsNullOrEmpty(Request.Params["ID"]))
                {
                    if (!Basic.bool_isTrue(ref_Basic.DBAcc.DataSetSel(@"

                            SELECT  dbo.[f_AdminsCategories__EXISTS](   
                                                                        " + Basic.secureInt(config_AdminID) + @"
                                                                        ,dbo.[f_Articles__CategoryID](  " + Basic.secureInt(Request.Params["ID"]) + @"
                                                                                                        ,NULL
                                                                                                        ,NULL
                                                                                                        ,0
                                                                                                        ,999        )
                                                                    )

                                                                    ").Tables[0].Rows[0][0]))
                    {
                        f_GoTo_Back(null);
                    }
                }
                #endregion
            }
            else if (Request.RawUrl.ToLower().IndexOf("/articles-permissions/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[8]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/articles-supervisors/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[8]))
                    f_GoTo_Back(null);

                #region Deep Validation
                if (!string.IsNullOrEmpty(Request.Params["ID"]))
                {
                    if (!Basic.bool_isTrue(ref_Basic.DBAcc.DataSetSel(@"

                            SELECT dbo.[f_AdminsCategories__EXISTS](    " + Basic.secureInt(config_AdminID) + @"
                                                                        ,dbo.[f_Articles__CategoryID](  dbo.[f_ArticlesSupervisors_Article_ID]( " + Basic.secureInt(Request.Params["ID"]) + @" )
                                                                                                        ,NULL
                                                                                                        ,NULL
                                                                                                        ,0
                                                                                                        ,999        )   )

                                                                ").Tables[0].Rows[0][0]))
                    {
                        f_GoTo_Back(null);
                    }
                }
                #endregion
            }
            else if (Request.RawUrl.ToLower().IndexOf("/articlesstructure/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/articlesstructure-items/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/categories/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[1])
                    && !Basic.bool_isTrue(config_AdminsPrivileges[2]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/certificates/") > 0)
            {
                if (Request.RawUrl.ToLower().IndexOf("/edit.aspx") > 0)
                {
                    if (!Basic.bool_isTrue(config_AdminsPrivileges[5]))
                        f_GoTo_Back(null);
                }
                else
                {
                    if (!Basic.bool_isTrue(config_AdminsPrivileges[5])
                        && ( !Basic.bool_isTrue(config_AdminsPrivileges[2])
                             || !Basic.bool_isTrue(config_AdminsCategories[1]) ) )
                        f_GoTo_Back(null);
                }
            }
            else if (Request.RawUrl.ToLower().IndexOf("/classes/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[8]))
                    f_GoTo_Back(null);

                #region Deep Validation
                if (!string.IsNullOrEmpty(Request.Params["ID"]))
                {
                    if (Convert.ToInt32(ref_Basic.DBAcc.DataSetSel(@"

                            SELECT  dbo.[f_Classes__isShow_forAdmin](   "+Basic.secureInt(Request.Params["ID"])+@"
                                                                        ,NULL
                                                                        ,NULL
                                                                        ,NULL
                                                                        ,NULL
                                                                        ,0
                                                                        ," + Basic.secureInt(config_AdminID) + @"
                                                                        ," + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "NULL") + @"   )

                                                                ").Tables[0].Rows[0][0])<0)
                    {
                        f_GoTo_Back(null);
                    }
                }
                #endregion
            }
            else if (Request.RawUrl.ToLower().IndexOf("/classifications/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                    f_GoTo_Back(null);

                #region Deep Validation
                if (!string.IsNullOrEmpty(Request.Params["ID"]))
                {
                    if (!Basic.bool_isTrue(ref_Basic.DBAcc.DataSetSel(@"

                            SELECT  dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                                        ,dbo.[f_Classifications_CategoryID](" + Basic.secureInt(Request.Params["ID"]) + @")       )

                                                                ").Tables[0].Rows[0][0]))
                    {
                        f_GoTo_Back(null);
                    }
                }
                #endregion
            }
            else if (Request.RawUrl.ToLower().IndexOf("/customslots/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[1]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/customSlots-articles/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2])
                    || !Basic.bool_isTrue(config_AdminsCategories[1]))
                    f_GoTo_Back(null);

                #region Deep Validation
                if (!Basic.bool_isTrue(ref_Basic.DBAcc.DataSetSel(@"

                            SELECT  dbo.[f_AdminsCategories__EXISTS](   " + Basic.secureInt(config_AdminID) + @"
                                                                        ,-1                                             )

                                                                ").Tables[0].Rows[0][0]))
                {
                    f_GoTo_Back(null);
                }
                #endregion
            }
            else if (Request.RawUrl.ToLower().IndexOf("/languages/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[1]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/memberships/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[6]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/memberships-types/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[1]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/module/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[1]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/questions/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/questions-options/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/quizzes-bonustrials/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/Supervisors/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[8]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/users/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[6])
                    && !Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/users-articles/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[2])
                    && !Basic.bool_isTrue(config_AdminsPrivileges[5])
                    && !Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/users-certificates/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[5])
                    && !Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/users-messages/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[7]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/users-quizzes/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/Users-CoinsUpdates/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/usersmessages-types/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[1]))
                    f_GoTo_Back(null);
            }
            else if (Request.RawUrl.ToLower().IndexOf("/usersquizzes-answers/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);

                #region Deep Validation
                if (!string.IsNullOrEmpty(Request.Params["UserQuizID"]))
                {
                    if (Convert.ToInt32(ref_Basic.DBAcc.DataSetSel(@"

                            SELECT  dbo.[f_Articles__isSupervisedBy_forUser] (  
                                                dbo.[f_ArticlesStructure_ArticleID] (
                                                            dbo.[f_Quizzes_ArticleStructureID]( [Quiz_ID] )
                                                                                    )
                                                ,[OnAt]
                                                ,[User_ID]
                                                ," + Basic.secureInt(config_AdminID) + @"
                                                ," + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "NULL") + @"
                                                                            )
                            FROM    [dbo].[Users-Quizzes]
                            WHERE   [ID]=" + Basic.secureInt(Request.Params["UserQuizID"]) + @"

                                                                ").Tables[0].Rows[0][0]) < 0)
                    {
                        f_GoTo_Back(null);
                    }
                }
                #endregion
            }
            else if (Request.RawUrl.ToLower().IndexOf("/usersquizzes-remarks/") > 0)
            {
                if (!Basic.bool_isTrue(config_AdminsPrivileges[3]))
                    f_GoTo_Back(null);

                #region Deep Validation
                if (!string.IsNullOrEmpty(Request.Params["UserQuizID"]))
                {
                    if (Convert.ToInt32(ref_Basic.DBAcc.DataSetSel(@"

                            SELECT  dbo.[f_Articles__isSupervisedBy_forUser](
                                                dbo.[f_ArticlesStructure_ArticleID] (
                                                            dbo.[f_Quizzes_ArticleStructureID]( [Quiz_ID] )
                                                                                    )
                                                ,[OnAt]
                                                ,[User_ID]
                                                ," + Basic.secureInt(config_AdminID) + @"
                                                ," + (!Basic.isNULL(config_AdminOnAt) ? "'" + Basic.secureDateTime(config_AdminOnAt) + "'" : "NULL") + @"
                                                                            )
                            FROM    [dbo].[Users-Quizzes]
                            WHERE   [ID]=" + Basic.secureInt(Request.Params["UserQuizID"]) + @"

                                                                ").Tables[0].Rows[0][0]) < 0)
                    {
                        f_GoTo_Back(null);
                    }
                }
                #endregion
            }
            #endregion
        }
    }


    public string f_URL_Back_nav()
    {
        return f_GoTo_Back_URL(null, false);
    }
    public string f_URL_Back_btn()
    {
        return f_GoTo_Back_URL(null, false);
    }

    public void f_GoTo_Back(string _ID)
    {
        Response.Redirect(f_GoTo_Back_URL(_ID, true) != null ? f_GoTo_Back_URL(_ID, true) : "../Home/");
    }
    public string f_GoTo_Back_URL(string _ID, bool _isAfterAction)
    {
        if (_isAfterAction && Request.Params["IDretURL"] != null && Request.Params["IDretURL"].Trim() != "")
        {
            return (Server.UrlDecode(Request.Params["IDretURL"]) + (_ID != null ? ((Server.UrlDecode(Request.Params["IDretURL"]).IndexOf("?") > 0 ? "&" : "?") + "IDret=" + _ID) : "") + (Request.Params["ret0URL"] != null ? ("&retURL=" + Server.UrlEncode(Server.UrlDecode(Request.Params["ret0URL"]))) : ""));
        }

        //--------------------------------------------------------------

        int int_retURL = 0;
        string str_URL = "";

        if (Request.Params["retURL3"] != null && Request.Params["retURL3"].Trim() != "")
        {
            int_retURL = 3;
            str_URL = Server.UrlDecode(Request.Params["retURL3"]);
        }
        else if (Request.Params["retURL2"] != null && Request.Params["retURL2"].Trim() != "")
        {
            int_retURL = 2;
            str_URL = Server.UrlDecode(Request.Params["retURL2"]);
        }
        else if (Request.Params["retURL"] != null && Request.Params["retURL"].Trim() != "")
        {
            int_retURL = 1;
            str_URL = Server.UrlDecode(Request.Params["retURL"]);
        }

        //----------------------------------
        if (str_URL.Trim() == "")
            return null;
        //----------------------------------

        if (Request.Params["retURL3"] != null && Request.Params["retURL3"].Trim() != ""
            && int_retURL != 3)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "retURL3", Server.UrlEncode(Request.Params["retURL3"]));
        }

        if (Request.Params["retURL2"] != null && Request.Params["retURL2"].Trim() != ""
            && int_retURL != 2)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "retURL2", Server.UrlEncode(Request.Params["retURL2"]));
        }

        if (Request.Params["retURL"] != null && Request.Params["retURL"].Trim() != ""
            && int_retURL != 1)
        {
            str_URL = Basic.f_URL_addParam(str_URL, "retURL", Server.UrlEncode(Request.Params["retURL"]));
        }

        //----

        return str_URL.Trim() != "" ? str_URL : null;
    }

    protected string f_retURL_Name(int _Level)
    {
        if (_Level == 1)
            return "retURL";
        else
            return "retURL"+_Level.ToString();
    }
    public string f_Form_retURL(int _Level)
    {
        return f_retURL_Name(_Level) + "=" + Server.UrlEncode(Basic.f_URL_removeParams(Request.RawUrl, "retURL,retURL2,retURL3,retURL4"))
            + (Basic.f_URL_hasParam(Request.RawUrl, f_retURL_Name(4)) && _Level != 4 ? "&" + f_retURL_Name(4) + "=" + Server.UrlEncode(Request.Params[f_retURL_Name(4)]) : "")
            + (Basic.f_URL_hasParam(Request.RawUrl, f_retURL_Name(3)) && _Level != 4 ? "&" + f_retURL_Name(3) + "=" + Server.UrlEncode(Request.Params[f_retURL_Name(3)]) : "")
            + (Basic.f_URL_hasParam(Request.RawUrl, f_retURL_Name(2)) && _Level != 4 ? "&" + f_retURL_Name(2) + "=" + Server.UrlEncode(Request.Params[f_retURL_Name(2)]) : "")
            + (Basic.f_URL_hasParam(Request.RawUrl, f_retURL_Name(1)) && _Level != 4 ? "&" + f_retURL_Name(1) + "=" + Server.UrlEncode(Request.Params[f_retURL_Name(1)]) : "");
    }

    public void f_goto_Login()
    {
        string str_URL_GO = "";
        string str_URL_retPage = Request.RawUrl;
        if (Request.Params["retURL"] != null && Request.Params["retURL"].Trim() != "")
        {
            str_URL_retPage = str_URL_retPage.Replace(Request.Params["retURL"], "")
                                            .Replace("&retURL=", "")
                                            .Replace("?retURL=", "");
        }
        str_URL_GO = "Default.aspx?retPage=" + Server.UrlEncode(str_URL_retPage);
        if (Request.Params["retURL"] != null && Request.Params["retURL"].Trim() != "")
        {
            str_URL_GO += "&retURL=" + Server.UrlEncode(Request.Params["retURL"]);
        }
        //-------
        Response.Redirect(str_URL_GO);
    }
    public void f_Check_isLoggedIn()
    {
        if (!ref_Basic_Admin.f_isLoggedIn())
        {
            f_goto_Login();
        }
    }
    

    private Size NewthumbSize(int currentwidth, int currentheight, int MaxWH)
    {
        //Calculate the Size of the New image  
        Double tempMultiplier;
        Size NewSize = new Size();
        if (currentheight > currentwidth) // portrait  
        {
            if (currentheight > MaxWH)
            {
                NewSize = new Size(Convert.ToInt32(currentwidth * MaxWH / currentheight), Convert.ToInt32(currentheight * MaxWH / currentheight));
            }
            else
            {
                NewSize = new Size(Convert.ToInt32(currentwidth), Convert.ToInt32(currentheight));
            }
        }
        else
        {
            if (currentwidth > MaxWH)
            {
                NewSize = new Size(Convert.ToInt32(currentwidth * MaxWH / currentwidth), Convert.ToInt32(currentheight * MaxWH / currentwidth));
            }
            else
            {
                NewSize = new Size(Convert.ToInt32(currentwidth), Convert.ToInt32(currentheight));
            }
        }


        return NewSize;
    }
    public void f_ImgRes_Save(string filepath, int MaxWH, string _filename, string _FolderPath)
    {
        System.Drawing.Image g = System.Drawing.Image.FromFile(filepath);
        ImageFormat thisFormat = g.RawFormat;
        Size thumbSize = new Size();
        thumbSize = NewthumbSize(g.Width, g.Height, MaxWH);

        //create a new Bitmap the size of the new image
        Bitmap imgOutput = new Bitmap(thumbSize.Width, thumbSize.Height);
        //create a new graphic from the Bitmap
        Graphics graphic = Graphics.FromImage((System.Drawing.Image)imgOutput);
        graphic.SmoothingMode = SmoothingMode.HighQuality;
        graphic.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphic.PixelOffsetMode = PixelOffsetMode.HighQuality;
        //draw the newly resized image
        graphic.DrawImage(g, 0, 0, thumbSize.Width, thumbSize.Height);

        System.IO.FileStream fs = new FileStream(Request.MapPath("") + "/" + _FolderPath + "/" + _filename, FileMode.OpenOrCreate);
        //imgOutput.Save(Response.OutputStream, thisFormat); //output to the user  
        imgOutput.Save(fs, thisFormat); //output to the user  

        //tidy up  
        //dispose and free up the resources
        graphic.Dispose();
        g.Dispose();
        imgOutput.Dispose();
        fs.Dispose();
        g = null;
    }
    public string f_ImgRes_SaveCroppedImage(string filepath, string id, double MaxW, double MaxH, string _FolderPath)
    {
        System.Drawing.Image image = System.Drawing.Image.FromFile(filepath);
        ImageFormat thisFormat = image.RawFormat;
        //ImageCodecInfo jpgInfo = ImageCodecInfo.GetImageEncoders()
        //                         .Where(codecInfo =>
        //                         codecInfo.MimeType == "image/jpeg").First();
        System.Drawing.Image finalImage = image;
        System.Drawing.Bitmap bitmap = null;
        try
        {
            int left = 0;
            int top = 0;
            int srcWidth = (int)MaxW;
            int srcHeight = (int)MaxH;
            bitmap = new System.Drawing.Bitmap(srcWidth, srcHeight);
            double croppedHeightToWidth = (double)srcHeight / srcWidth;
            double croppedWidthToHeight = (double)srcWidth / srcHeight;

            if (image.Width > image.Height)
            {
                srcWidth = (int)(Math.Round(image.Height * croppedWidthToHeight));
                if (srcWidth < image.Width)
                {
                    srcHeight = image.Height;
                    left = (image.Width - srcWidth) / 2;
                }
                else
                {
                    srcHeight = (int)Math.Round(image.Height * ((double)image.Width / srcWidth));
                    srcWidth = image.Width;
                    top = (image.Height - srcHeight) / 2;
                }
            }
            else
            {
                srcHeight = (int)(Math.Round(image.Width * croppedHeightToWidth));
                if (srcHeight < image.Height)
                {
                    srcWidth = image.Width;
                    top = (image.Height - srcHeight) / 2;
                }
                else
                {
                    srcWidth = (int)Math.Round(image.Width * ((double)image.Height / srcHeight));
                    srcHeight = image.Height;
                    left = (image.Width - srcWidth) / 2;
                }
            }
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                new Rectangle(left, top, srcWidth, srcHeight), GraphicsUnit.Pixel);

                g.Dispose();

            }
            finalImage = bitmap;
        }
        catch { }
        try
        {
            using (EncoderParameters encParams = new EncoderParameters(1))
            {
                encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, (long)100);
                //quality should be in the range 
                //[0..100] .. 100 for max, 0 for min (0 best compression)
                //finalImage.Save(Request.MapPath("") + "\\Photos\\" + id.ToString() + "_" + MaxWH.ToString() + filepath.Substring(filepath.LastIndexOf(".")), thisFormat);//., encParams);
                finalImage.Save(Request.MapPath("") + _FolderPath + id.ToString() + "_crpd.png");//., encParams);

                image.Dispose();
                finalImage.Dispose();
                bitmap.Dispose();


                return Request.MapPath("") + _FolderPath + id.ToString() + "_crpd.png";
            }
        }
        catch { }
        if (bitmap != null)
        {
            bitmap.Dispose();
        }

        image.Dispose();
        finalImage.Dispose();
        bitmap.Dispose();

        return null;
    }
    

    protected Boolean f_DeletePhoto(string _Folder, string _ID)
    {
        try
        {
            System.IO.File.Delete(Request.MapPath("") + "/../" + _Folder + "/" + _ID + ".png");
            System.IO.File.Delete(Request.MapPath("") + "/../" + _Folder + "/" + _ID + "_crpd.png");
        }
        catch
        {
            return false;
        }
        return true;
    }
    protected Boolean f_DeleteFolder(string _Folder)
    {
        try
        {
            //System.IO.Directory.Delete(_Folder.EndsWith("\\") ? _Folder.Substring(0, _Folder.Length - 2) : _Folder, true);
            System.IO.Directory.Delete(_Folder, true);
        }
        catch
        {
            return false;
        }
        return true;
    }
    protected Boolean f_DeleteFolder_Contents(string _Folder)
    {
        try
        {
            foreach (object mFile_loopVariable in System.IO.Directory.GetFiles(_Folder))
            {
                System.IO.File.Delete(mFile_loopVariable.ToString());
            }

            foreach (object mDirectory_loopVariable in System.IO.Directory.GetDirectories(_Folder))
            {
                f_DeleteFolder_Contents(mDirectory_loopVariable.ToString());
            }
        }
        catch
        {
            return false;
        }
        return true;
    }
}

