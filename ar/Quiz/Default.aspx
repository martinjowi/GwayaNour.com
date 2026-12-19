<%@ Page Title="" Language="C#" MasterPageFile="../AppMaster.master" AutoEventWireup="true" CodeFile="../../Code/Quiz/Default.aspx.cs" Inherits="Quiz_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head_PRE2" Runat="Server">

<script type='text/javascript' src="../../JS/Specials/Quiz.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="head_POST2" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Header2" Runat="Server">
</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="Body2" Runat="Server">

<%
    /* ============================================================
       QUESTION STATE
       ============================================================ */
    if (!Basic.isNULL(DS_nextQuestion)
        && !Basic.f_DS_isEmpty(DS_nextQuestion))
    {
        int int_Total = 0;
        int int_Current = 0;
        try { int_Total = Convert.ToInt32(var_QuestionsCounter_Total); } catch { int_Total = 0; }
        try { int_Current = Convert.ToInt32(var_QuestionsCounter_Current); } catch { int_Current = 0; }
%>
<div class="gn-wrap" data-pagetitle="الاسئلة">

    <div class="gn-quiz-head">
        <span class="gn-quiz-count">سؤال <%= var_QuestionsCounter_Current %> / <%= var_QuestionsCounter_Total %></span>
        <span class="gn-quiz-label">اختبر نفسك</span>
    </div>

    <div class="gn-segments">
        <%
            for (int i = 1; i <= int_Total; i++)
            {
        %>
        <i class="<%= i <= int_Current ? "is-on" : "" %>"></i>
        <%
            }
        %>
    </div>

    <div class="gn-question">
        <div class="hint">اختر الإجابة الصحيحة</div>
        <div class="q"><%= DS_nextQuestion.Tables[0].Rows[0]["Title"].ToString() %></div>
    </div>

    <div class="gn-options">
        <%
            string[] arr_Letters = { "أ", "ب", "ج", "د", "هـ", "و" };
            int int_OptionIdx = 0;
            foreach (System.Data.DataRow DR in DS_nextQuestion.Tables[1].Rows)
            {
                string str_Letter = int_OptionIdx < arr_Letters.Length
                                        ? arr_Letters[int_OptionIdx]
                                        : (int_OptionIdx + 1).ToString();
        %>
        <a class="gn-option" href='<%= Basic.f_URL_addParam("QuestionOptionID", DR["ID"].ToString()) %>'>
            <span class="letter"><%= str_Letter %></span>
            <span class="txt"><%= DR["Title"] %></span>
        </a>
        <%
                int_OptionIdx++;
            }
        %>
    </div>

    <div style="margin-top:22px">
        <a href='<%= f_Exit_url() %>' class="gn-btn gn-btn-outline">الرجوع</a>
    </div>

</div>
<%
    }
%>


<%
    /* ============================================================
       RESULT STATE
       ============================================================ */
    if (!Basic.isNULL(DR_QuizResult)
        && DR_QuizResult[0] != Convert.DBNull)
    {
        bool bool_Passed = Basic.bool_isTrue(DR_QuizResult["isPassed"]);
%>
<div class="gn-result" data-pagetitle="نتيجة الاختبار">


    <% if (bool_Passed) { %>
    <div class="gn-confetti" aria-hidden="true">
        <i style="top:26px;left:34px;background:#E53935;transform:rotate(20deg)"></i>
        <i style="top:64px;left:300px;background:#FACC15;transform:rotate(-30deg)"></i>
        <i style="top:130px;left:70px;background:#1F5A8C;transform:rotate(50deg)"></i>
        <i style="top:170px;left:290px;background:#E53935;transform:rotate(-15deg)"></i>
        <i style="top:22px;left:160px;background:#FACC15;transform:rotate(10deg)"></i>
        <i style="top:110px;left:250px;background:#1F5A8C;transform:rotate(-20deg)"></i>
    </div>

    <div class="gn-result-smiley" aria-hidden="true">
        <svg viewBox="0 0 100 100" fill="none">
            <circle cx="50" cy="50" r="44" fill="#FACC15"/>
            <circle cx="35" cy="39" r="4" fill="#17324D"/>
            <circle cx="65" cy="39" r="4" fill="#17324D"/>
            <path d="M30 55 Q50 80 70 55"
                stroke="#17324D"
                stroke-width="5"
                stroke-linecap="round"
                fill="none"/>
        </svg>
    </div>
    <div class="big">مبروك، نجحت في الأسئلة!</div>

    <div class="gn-result-stars" aria-hidden="true">
        <svg viewBox="0 0 24 24" fill="currentColor"><path d="M12 2l2.9 6.3 6.9.8-5.1 4.7 1.4 6.8L12 17.8 5.9 20.6l1.4-6.8L2.2 9.1l6.9-.8z"/></svg>
        <svg viewBox="0 0 24 24" fill="currentColor"><path d="M12 2l2.9 6.3 6.9.8-5.1 4.7 1.4 6.8L12 17.8 5.9 20.6l1.4-6.8L2.2 9.1l6.9-.8z"/></svg>
        <svg viewBox="0 0 24 24" fill="currentColor"><path d="M12 2l2.9 6.3 6.9.8-5.1 4.7 1.4 6.8L12 17.8 5.9 20.6l1.4-6.8L2.2 9.1l6.9-.8z"/></svg>
    </div>
    <% } else { %>
    <div class="gn-result-smiley gn-result-smiley-sad" aria-hidden="true">
        <svg viewBox="0 0 100 100" fill="none">
            <circle cx="50" cy="50" r="44" fill="#C5D3E3"/>
            <circle cx="35" cy="39" r="4" fill="#17324D"/>
            <circle cx="65" cy="39" r="4" fill="#17324D"/>
            <path d="M30 70 Q50 45 70 70"
                stroke="#17324D"
                stroke-width="5"
                stroke-linecap="round"
                fill="none"/>
        </svg>
    </div>
    <div class="gn-result-stars" aria-hidden="true">
        <svg viewBox="0 0 24 24" fill="currentColor" style="color:#C5D3E3"><path d="M12 2l2.9 6.3 6.9.8-5.1 4.7 1.4 6.8L12 17.8 5.9 20.6l1.4-6.8L2.2 9.1l6.9-.8z"/></svg>
        <svg viewBox="0 0 24 24" fill="currentColor" style="color:#C5D3E3"><path d="M12 2l2.9 6.3 6.9.8-5.1 4.7 1.4 6.8L12 17.8 5.9 20.6l1.4-6.8L2.2 9.1l6.9-.8z"/></svg>
        <svg viewBox="0 0 24 24" fill="currentColor" style="color:#C5D3E3"><path d="M12 2l2.9 6.3 6.9.8-5.1 4.7 1.4 6.8L12 17.8 5.9 20.6l1.4-6.8L2.2 9.1l6.9-.8z"/></svg>
    </div>
    <div class="big">للأسف، منجحتش في الأسئلة</div>
    <% } %>

    <div class="gn-score-card">
        <div class="gn-score-label"><%= Basic_Common.f_TXT(7, (int)config_Lang_ID) %></div>
        <div class="gn-score"><%= DR_QuizResult["CorrectAnswers"].ToString() %> <span>/ <%= DR_QuizResult["Questions"].ToString() %></span></div>
        <%
            if (bool_Passed
                && !Basic.isNULL(DR_QuizResult["bonusCoins"]))
            {
        %>
        <div class="gn-coin-pill">
            +<%= DR_QuizResult["bonusCoins"].ToString() %>
            <span class="gn-coin-icon" aria-hidden="true"></span>
        </div>
        <%
            }
        %>
    </div>

    <div style="margin-top:22px">
        <a href='<%= f_Exit_url() %>' class="gn-btn gn-btn-outline">الرجوع</a>
    </div>

</div>
<%
    }
%>


<%
    /* ============================================================
       ANSWER FEEDBACK TOAST
       ============================================================ */
    if (!Basic.isNULL(var_AnswerIsCorrect))
    {
        bool bool_AnswerCorrect = Basic.bool_isTrue(var_AnswerIsCorrect);
%>

<div class="gn-result-overlay -_Dismiss <%= bool_AnswerCorrect ? "is-correct" : "is-wrong" %>"
     data-gn-autohide="1000">

    <div class="gn-result-content">

        <span class="gn-result-icon" aria-hidden="true">
            <% if (bool_AnswerCorrect) { %>
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor"
                 stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                <path d="M20 6 9 17l-5-5"/>
            </svg>
            <% } else { %>
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor"
                 stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round">
                <path d="M18 6 6 18M6 6l12 12"/>
            </svg>
            <% } %>
        </span>

        <h1>
            <%= bool_AnswerCorrect ? "إجابة صحيحة!" : "إجابة خاطئة" %>
        </h1>
    </div>
</div>

<%
    }
%>

</asp:Content>
