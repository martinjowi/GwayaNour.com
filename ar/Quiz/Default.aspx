<%@ Page Title="" Language="C#" MasterPageFile="../MasterPage.master" AutoEventWireup="true" CodeFile="../../Code/Quiz/Default.aspx.cs" Inherits="Quiz_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE" Runat="Server">

<script type='text/javascript' src="../../JS/Specials/Quiz.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body" Runat="Server">










<div class="content -_Main full-height _Quiz_" data-pagetitle="الاسئلة">
    























    

    <%
        if (!Basic.isNULL(DS_nextQuestion)
            && !Basic.f_DS_isEmpty(DS_nextQuestion))
        {
    %>
    <div class="fs-hero-wrap">
        <!--
        <div class="bg" data-bg="../../CONFIG/_/Login/BG.png"></div>
        <div class="overlay"></div>
        -->
		<h3 class="comment-reply-title -_QuestionsCounter">
        <div class="comment-title-area crunchify-text">
            <div class="pr-subtitle -Light">
            <table border=0 cellpadding=0 cellspacing=0>
            <tr>
            <td>سؤال&nbsp;</td>
            <td><span class="-Current"><%= var_QuestionsCounter_Current %></span></td>
            <td><span class="-Total">/<%= var_QuestionsCounter_Total %></span></td>
            </tr>
            </table>
            </div>
        </div>                          
        </h3>

        <div class="error-wrap fl-wrap">
        <div class="container">
                                
            <div id="respond" class="comment-respond -_Question">


		    <h3 id="reply-title" class="comment-reply-title">
            <div class="comment-title-area crunchify-text"><div class="pr-subtitle -Light"><span><%= DS_nextQuestion.Tables[0].Rows[0]["Title"].ToString() %></span></div></div>
            <div class="section-separator fl-wrap sp2"><span></span></div>                             
            </h3>
                            
            <div class="add-comment custom-form">
                            
            <div class="row">
            <% 
            foreach (System.Data.DataRow DR in DS_nextQuestion.Tables[1].Rows)
                {
            %>
            <div class="col-md-6 -_Option"><a class="btn ajax  fl-btn color-bg" href='<%= Basic.f_URL_addParam("QuestionOptionID",DR["ID"].ToString()) %>'><span><%= DR["Title"] %></span></a></div>
            <% 
                }
            %>
            </div>
                                          
       


            </div>

		    <h3 id="H4" class="comment-reply-title">            
            <div class="comment-title-area crunchify-text"><div class="pr-subtitle -Light"></div></div>
            <div class="section-separator fl-wrap sp2"><span></span></div>
            <a href='<%= f_Exit_url() %>' class="btn flat-btn xcolor-bg ajax -_Quiz-Back"><span>الرجوع</span></a>         
            </h3>

            </div>

        </div>
        </div>
        <div class="body-color-bg"></div>
    </div>
    <% 
        }
    %>



























    <% 
        if (!Basic.isNULL(DR_QuizResult) 
            && DR_QuizResult[0]!=Convert.DBNull)
        {
    %>
        <% 
            if (Basic.bool_isTrue(DR_QuizResult["isPassed"]))
            {
        %>
    <div class="fs-hero-wrap -FullMasg -Success">
        <div class="bg" data-bg="../../CONFIG/_/Quiz/splash-Success.gif"></div>
        <div class="overlay"></div>
        <div class="error-wrap fl-wrap">
        <div class="container">
                                
            <div id="Div1" class="comment-respond -_Question">

		    <h3 id="H1" class="comment-reply-title">
            <div class="comment-title-area crunchify-text"><div class="pr-subtitle -Light"><span>مبروك, نجحت في الاسئلة</span></div></div>
            <div class="section-separator fl-wrap sp2"><span></span></div>                             
            </h3>
                            
            <div class="add-comment custom-form -_QuizResult">
                            
            <div class="row">
            <% 
                if (!Basic.isNULL(DR_QuizResult["Mark%"]))
                {
            %>
            <div class="col-md-12 -_Option -MainTxt"><a><orange><%= Basic_Common.f_TXT(7, (int)config_Lang_ID) %></orange>&nbsp;<orange><%= DR_QuizResult["CorrectAnswers"].ToString() %></orange> / <white><%= DR_QuizResult["Questions"].ToString()%></white></a></div>
            <% 
                }
            %>
            <% 
                if (!Basic.isNULL(DR_QuizResult["bonusCoins"]))
                {
            %>
            <div class="col-md-12 -_Option -SubTxt"><a><white>+<%= DR_QuizResult["bonusCoins"].ToString()%>&nbsp;<i class='-icon -_M -_Sub'><svg aria-hidden='true' focusable='false' data-prefix='fas' data-icon='coins' class='svg-inline--fa fa-coins fa-w-16' role='img' xmlns='http://www.w3.org/2000/svg' viewBox='0 0 512 512'><path fill='currentColor' d='M0 405.3V448c0 35.3 86 64 192 64s192-28.7 192-64v-42.7C342.7 434.4 267.2 448 192 448S41.3 434.4 0 405.3zM320 128c106 0 192-28.7 192-64S426 0 320 0 128 28.7 128 64s86 64 192 64zM0 300.4V352c0 35.3 86 64 192 64s192-28.7 192-64v-51.6c-41.3 34-116.9 51.6-192 51.6S41.3 334.4 0 300.4zm416 11c57.3-11.1 96-31.7 96-55.4v-42.7c-23.2 16.4-57.3 27.6-96 34.5v63.6zM192 160C86 160 0 195.8 0 240s86 80 192 80 192-35.8 192-80-86-80-192-80zm219.3 56.3c60-10.8 100.7-32 100.7-56.3v-42.7c-35.5 25.1-96.5 38.6-160.7 41.8 29.5 14.3 51.2 33.5 60 57.2z'></path></svg></i></white></a></div>
            <% 
                }
            %>
            </div>
                            

            <a href='<%= f_Exit_url() %>' class="btn flat-btn xcolor-bg ajax"><span>الرجوع</span></a>


            </div>

            </div>

        </div>
        </div>
        <div class="body-color-bg"></div>
    </div>
        <% 
            }       
        %>
    
        <% 
            if (!Basic.bool_isTrue(DR_QuizResult["isPassed"]))
            {
        %>
    <div class="fs-hero-wrap -FullMasg -Success">
        <div class="bg" data-bg="../../CONFIG/_/Quiz/splash-Failed.gif"></div>
        <div class="overlay"></div>
        <div class="error-wrap fl-wrap">
        <div class="container">
                                
            <div class="comment-respond -_Question">

		    <h3 id="H3" class="comment-reply-title">
            <div class="comment-title-area crunchify-text"><div class="pr-subtitle -Light"><span>للأسف, منجحتش في الاسئلة</span></div></div>
            <div class="section-separator fl-wrap sp2"><span></span></div>                             
            </h3>
                            
            <div class="add-comment custom-form">
                            
            <div class="row">
            <div class="col-md-12 -_Option -MainTxt"><a><orange><%= Basic_Common.f_TXT(7, (int)config_Lang_ID) %></orange>&nbsp;<orange><%= DR_QuizResult["CorrectAnswers"].ToString() %></orange> / <white><%= DR_QuizResult["Questions"].ToString()%></white></a></div>
            </div>
                            
            <!--<a href="../User-Info/" class="btn flat-btn color-bg ajax"><span>عيد الاسئلة</span></a>-->              

            <a href='<%= f_Exit_url() %>' class="btn flat-btn xcolor-bg ajax"><span>الرجوع</span></a>
    

            </div>

            </div>

        </div>
        </div>
        <div class="body-color-bg"></div>
    </div>
        <% 
            }       
        %>
    <% 
        }
    %>

















    
    <% 
        if (!Basic.isNULL(var_AnswerIsCorrect)
            && Basic.bool_isTrue(var_AnswerIsCorrect))
        {
    %>
    <div class="fs-hero-wrap -FullMasg -_Dismiss -CorrectAnswer">
        <div class="bg" data-bg="../../CONFIG/_/Quiz/splash-CorrectAnswer.gif"></div>
    </div>
    <% 
        }
    %>
    
    <% 
        if (!Basic.isNULL(var_AnswerIsCorrect)
            && !Basic.bool_isTrue(var_AnswerIsCorrect))
        {
    %>
    <div class="fs-hero-wrap -FullMasg -_Dismiss -WrongAnswer">
        <div class="bg" data-bg="../../CONFIG/_/Quiz/splash-WrongAnswer.gif"></div>
    </div>
    <% 
        }
    %>
    
    <% 
        if (!Basic.isNULL(var_AnswerIsCorrect))
        {
    %>
    <script>
        $(function () {
            setTimeout(
            function () {
                $(".-_Dismiss").hide("slow", function () { });
            }, 5000);
        });
    </script>
    <% 
        }
    %>















</div>






                





</asp:Content>

