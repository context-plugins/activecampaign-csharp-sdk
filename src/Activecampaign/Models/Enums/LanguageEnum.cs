using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>af</c> - Afrikaans</description></item>
///   <item><description><c>sq</c> - Albanian</description></item>
///   <item><description><c>ar</c> - Arabic</description></item>
///   <item><description><c>az</c> - Azerbaijani</description></item>
///   <item><description><c>bn</c> - Bengali</description></item>
///   <item><description><c>bg</c> - Bulgarian</description></item>
///   <item><description><c>ca</c> - Catalan</description></item>
///   <item><description><c>zh_CN</c> - Chinese (CHN)</description></item>
///   <item><description><c>zh_HK</c> - Chinese (HKG)</description></item>
///   <item><description><c>zh_TW</c> - Chinese (TAI)</description></item>
///   <item><description><c>hr</c> - Croatian</description></item>
///   <item><description><c>cs</c> - Czech</description></item>
///   <item><description><c>da</c> - Danish</description></item>
///   <item><description><c>nl</c> - Dutch</description></item>
///   <item><description><c>en</c> - English</description></item>
///   <item><description><c>en_GB</c> - English (UK)</description></item>
///   <item><description><c>en_US</c> - English (US)</description></item>
///   <item><description><c>et</c> - Estonian</description></item>
///   <item><description><c>fil</c> - Filipino</description></item>
///   <item><description><c>fi</c> - Finnish</description></item>
///   <item><description><c>fr</c> - French</description></item>
///   <item><description><c>ka</c> - Georgian</description></item>
///   <item><description><c>de</c> - German</description></item>
///   <item><description><c>el</c> - Greek</description></item>
///   <item><description><c>gu</c> - Gujarati</description></item>
///   <item><description><c>ha</c> - Hausa</description></item>
///   <item><description><c>he</c> - Hebrew</description></item>
///   <item><description><c>hi</c> - Hindi</description></item>
///   <item><description><c>hu</c> - Hungarian</description></item>
///   <item><description><c>id</c> - Indonesian</description></item>
///   <item><description><c>ga</c> - Irish</description></item>
///   <item><description><c>it</c> - Italian</description></item>
///   <item><description><c>ja</c> - Japanese</description></item>
///   <item><description><c>kn</c> - Kannada</description></item>
///   <item><description><c>kk</c> - Kazakh</description></item>
///   <item><description><c>rw_RW</c> - Kinyarwanda</description></item>
///   <item><description><c>ko</c> - Korean</description></item>
///   <item><description><c>ky_KG</c> - Kyrgyz (Kyrgyzstan)</description></item>
///   <item><description><c>lo</c> - Lao</description></item>
///   <item><description><c>lv</c> - Latvian</description></item>
///   <item><description><c>lt</c> - Lithuanian</description></item>
///   <item><description><c>mk</c> - Macedonian</description></item>
///   <item><description><c>ms</c> - Malay</description></item>
///   <item><description><c>ml</c> - Malayalam</description></item>
///   <item><description><c>mr</c> - Marathi</description></item>
///   <item><description><c>nb</c> - Norwegian</description></item>
///   <item><description><c>fa</c> - Persian</description></item>
///   <item><description><c>pl</c> - Polish</description></item>
///   <item><description><c>pt_BR</c> - Portuguese (BR)</description></item>
///   <item><description><c>pt_PT</c> - Portuguese (POR)</description></item>
///   <item><description><c>pa</c> - Punjabi</description></item>
///   <item><description><c>ro</c> - Romanian</description></item>
///   <item><description><c>ru</c> - Russian</description></item>
///   <item><description><c>sr</c> - Serbian</description></item>
///   <item><description><c>sk</c> - Slovak</description></item>
///   <item><description><c>sl</c> - Slovenian</description></item>
///   <item><description><c>es</c> - Spanish</description></item>
///   <item><description><c>es_AR</c> - Spanish (ARG)</description></item>
///   <item><description><c>es_ES</c> - Spanish (SPA)</description></item>
///   <item><description><c>es_MX</c> - Spanish (MEX)</description></item>
///   <item><description><c>sw</c> - Swahili</description></item>
///   <item><description><c>sv</c> - Swedish</description></item>
///   <item><description><c>ta</c> - Tamil</description></item>
///   <item><description><c>te</c> - Telugu</description></item>
///   <item><description><c>th</c> - Thai</description></item>
///   <item><description><c>tr</c> - Turkish</description></item>
///   <item><description><c>uk</c> - Ukrainian</description></item>
///   <item><description><c>ur</c> - Urdu</description></item>
///   <item><description><c>uz</c> - Uzbek</description></item>
///   <item><description><c>vi</c> - Vietnamese</description></item>
///   <item><description><c>zu</c> - Zulu</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LanguageEnum>))]
public sealed class LanguageEnum : OpenStringEnum<LanguageEnum>
{
    private LanguageEnum(string value) : base(value)
    {
    }

    public static readonly LanguageEnum Af = new("af");

    public static readonly LanguageEnum Sq = new("sq");

    public static readonly LanguageEnum Ar = new("ar");

    public static readonly LanguageEnum Az = new("az");

    public static readonly LanguageEnum Bn = new("bn");

    public static readonly LanguageEnum Bg = new("bg");

    public static readonly LanguageEnum Ca = new("ca");

    public static readonly LanguageEnum ZhCn = new("zh_CN");

    public static readonly LanguageEnum ZhHk = new("zh_HK");

    public static readonly LanguageEnum ZhTw = new("zh_TW");

    public static readonly LanguageEnum Hr = new("hr");

    public static readonly LanguageEnum Cs = new("cs");

    public static readonly LanguageEnum Da = new("da");

    public static readonly LanguageEnum Nl = new("nl");

    public static readonly LanguageEnum En = new("en");

    public static readonly LanguageEnum EnGb = new("en_GB");

    public static readonly LanguageEnum EnUs = new("en_US");

    public static readonly LanguageEnum Et = new("et");

    public static readonly LanguageEnum Fil = new("fil");

    public static readonly LanguageEnum Fi = new("fi");

    public static readonly LanguageEnum Fr = new("fr");

    public static readonly LanguageEnum Ka = new("ka");

    public static readonly LanguageEnum De = new("de");

    public static readonly LanguageEnum El = new("el");

    public static readonly LanguageEnum Gu = new("gu");

    public static readonly LanguageEnum Ha = new("ha");

    public static readonly LanguageEnum He = new("he");

    public static readonly LanguageEnum Hi = new("hi");

    public static readonly LanguageEnum Hu = new("hu");

    public static readonly LanguageEnum Id = new("id");

    public static readonly LanguageEnum Ga = new("ga");

    public static readonly LanguageEnum It = new("it");

    public static readonly LanguageEnum Ja = new("ja");

    public static readonly LanguageEnum Kn = new("kn");

    public static readonly LanguageEnum Kk = new("kk");

    public static readonly LanguageEnum RwRw = new("rw_RW");

    public static readonly LanguageEnum Ko = new("ko");

    public static readonly LanguageEnum KyKg = new("ky_KG");

    public static readonly LanguageEnum Lo = new("lo");

    public static readonly LanguageEnum Lv = new("lv");

    public static readonly LanguageEnum Lt = new("lt");

    public static readonly LanguageEnum Mk = new("mk");

    public static readonly LanguageEnum Ms = new("ms");

    public static readonly LanguageEnum Ml = new("ml");

    public static readonly LanguageEnum Mr = new("mr");

    public static readonly LanguageEnum Nb = new("nb");

    public static readonly LanguageEnum Fa = new("fa");

    public static readonly LanguageEnum Pl = new("pl");

    public static readonly LanguageEnum PtBr = new("pt_BR");

    public static readonly LanguageEnum PtPt = new("pt_PT");

    public static readonly LanguageEnum Pa = new("pa");

    public static readonly LanguageEnum Ro = new("ro");

    public static readonly LanguageEnum Ru = new("ru");

    public static readonly LanguageEnum Sr = new("sr");

    public static readonly LanguageEnum Sk = new("sk");

    public static readonly LanguageEnum Sl = new("sl");

    public static readonly LanguageEnum Es = new("es");

    public static readonly LanguageEnum EsAr = new("es_AR");

    public static readonly LanguageEnum EsEs = new("es_ES");

    public static readonly LanguageEnum EsMx = new("es_MX");

    public static readonly LanguageEnum Sw = new("sw");

    public static readonly LanguageEnum Sv = new("sv");

    public static readonly LanguageEnum Ta = new("ta");

    public static readonly LanguageEnum Te = new("te");

    public static readonly LanguageEnum Th = new("th");

    public static readonly LanguageEnum Tr = new("tr");

    public static readonly LanguageEnum Uk = new("uk");

    public static readonly LanguageEnum Ur = new("ur");

    public static readonly LanguageEnum Uz = new("uz");

    public static readonly LanguageEnum Vi = new("vi");

    public static readonly LanguageEnum Zu = new("zu");

    public TResult Match<TResult>(Func<TResult> onAf,
        Func<TResult> onSq,
        Func<TResult> onAr,
        Func<TResult> onAz,
        Func<TResult> onBn,
        Func<TResult> onBg,
        Func<TResult> onCa,
        Func<TResult> onZhCn,
        Func<TResult> onZhHk,
        Func<TResult> onZhTw,
        Func<TResult> onHr,
        Func<TResult> onCs,
        Func<TResult> onDa,
        Func<TResult> onNl,
        Func<TResult> onEn,
        Func<TResult> onEnGb,
        Func<TResult> onEnUs,
        Func<TResult> onEt,
        Func<TResult> onFil,
        Func<TResult> onFi,
        Func<TResult> onFr,
        Func<TResult> onKa,
        Func<TResult> onDe,
        Func<TResult> onEl,
        Func<TResult> onGu,
        Func<TResult> onHa,
        Func<TResult> onHe,
        Func<TResult> onHi,
        Func<TResult> onHu,
        Func<TResult> onId,
        Func<TResult> onGa,
        Func<TResult> onIt,
        Func<TResult> onJa,
        Func<TResult> onKn,
        Func<TResult> onKk,
        Func<TResult> onRwRw,
        Func<TResult> onKo,
        Func<TResult> onKyKg,
        Func<TResult> onLo,
        Func<TResult> onLv,
        Func<TResult> onLt,
        Func<TResult> onMk,
        Func<TResult> onMs,
        Func<TResult> onMl,
        Func<TResult> onMr,
        Func<TResult> onNb,
        Func<TResult> onFa,
        Func<TResult> onPl,
        Func<TResult> onPtBr,
        Func<TResult> onPtPt,
        Func<TResult> onPa,
        Func<TResult> onRo,
        Func<TResult> onRu,
        Func<TResult> onSr,
        Func<TResult> onSk,
        Func<TResult> onSl,
        Func<TResult> onEs,
        Func<TResult> onEsAr,
        Func<TResult> onEsEs,
        Func<TResult> onEsMx,
        Func<TResult> onSw,
        Func<TResult> onSv,
        Func<TResult> onTa,
        Func<TResult> onTe,
        Func<TResult> onTh,
        Func<TResult> onTr,
        Func<TResult> onUk,
        Func<TResult> onUr,
        Func<TResult> onUz,
        Func<TResult> onVi,
        Func<TResult> onZu,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Af => onAf(),
            _ when this == Sq => onSq(),
            _ when this == Ar => onAr(),
            _ when this == Az => onAz(),
            _ when this == Bn => onBn(),
            _ when this == Bg => onBg(),
            _ when this == Ca => onCa(),
            _ when this == ZhCn => onZhCn(),
            _ when this == ZhHk => onZhHk(),
            _ when this == ZhTw => onZhTw(),
            _ when this == Hr => onHr(),
            _ when this == Cs => onCs(),
            _ when this == Da => onDa(),
            _ when this == Nl => onNl(),
            _ when this == En => onEn(),
            _ when this == EnGb => onEnGb(),
            _ when this == EnUs => onEnUs(),
            _ when this == Et => onEt(),
            _ when this == Fil => onFil(),
            _ when this == Fi => onFi(),
            _ when this == Fr => onFr(),
            _ when this == Ka => onKa(),
            _ when this == De => onDe(),
            _ when this == El => onEl(),
            _ when this == Gu => onGu(),
            _ when this == Ha => onHa(),
            _ when this == He => onHe(),
            _ when this == Hi => onHi(),
            _ when this == Hu => onHu(),
            _ when this == Id => onId(),
            _ when this == Ga => onGa(),
            _ when this == It => onIt(),
            _ when this == Ja => onJa(),
            _ when this == Kn => onKn(),
            _ when this == Kk => onKk(),
            _ when this == RwRw => onRwRw(),
            _ when this == Ko => onKo(),
            _ when this == KyKg => onKyKg(),
            _ when this == Lo => onLo(),
            _ when this == Lv => onLv(),
            _ when this == Lt => onLt(),
            _ when this == Mk => onMk(),
            _ when this == Ms => onMs(),
            _ when this == Ml => onMl(),
            _ when this == Mr => onMr(),
            _ when this == Nb => onNb(),
            _ when this == Fa => onFa(),
            _ when this == Pl => onPl(),
            _ when this == PtBr => onPtBr(),
            _ when this == PtPt => onPtPt(),
            _ when this == Pa => onPa(),
            _ when this == Ro => onRo(),
            _ when this == Ru => onRu(),
            _ when this == Sr => onSr(),
            _ when this == Sk => onSk(),
            _ when this == Sl => onSl(),
            _ when this == Es => onEs(),
            _ when this == EsAr => onEsAr(),
            _ when this == EsEs => onEsEs(),
            _ when this == EsMx => onEsMx(),
            _ when this == Sw => onSw(),
            _ when this == Sv => onSv(),
            _ when this == Ta => onTa(),
            _ when this == Te => onTe(),
            _ when this == Th => onTh(),
            _ when this == Tr => onTr(),
            _ when this == Uk => onUk(),
            _ when this == Ur => onUr(),
            _ when this == Uz => onUz(),
            _ when this == Vi => onVi(),
            _ when this == Zu => onZu(),
            _ => otherwise(Value)
        };

    public void Match(Action onAf,
        Action onSq,
        Action onAr,
        Action onAz,
        Action onBn,
        Action onBg,
        Action onCa,
        Action onZhCn,
        Action onZhHk,
        Action onZhTw,
        Action onHr,
        Action onCs,
        Action onDa,
        Action onNl,
        Action onEn,
        Action onEnGb,
        Action onEnUs,
        Action onEt,
        Action onFil,
        Action onFi,
        Action onFr,
        Action onKa,
        Action onDe,
        Action onEl,
        Action onGu,
        Action onHa,
        Action onHe,
        Action onHi,
        Action onHu,
        Action onId,
        Action onGa,
        Action onIt,
        Action onJa,
        Action onKn,
        Action onKk,
        Action onRwRw,
        Action onKo,
        Action onKyKg,
        Action onLo,
        Action onLv,
        Action onLt,
        Action onMk,
        Action onMs,
        Action onMl,
        Action onMr,
        Action onNb,
        Action onFa,
        Action onPl,
        Action onPtBr,
        Action onPtPt,
        Action onPa,
        Action onRo,
        Action onRu,
        Action onSr,
        Action onSk,
        Action onSl,
        Action onEs,
        Action onEsAr,
        Action onEsEs,
        Action onEsMx,
        Action onSw,
        Action onSv,
        Action onTa,
        Action onTe,
        Action onTh,
        Action onTr,
        Action onUk,
        Action onUr,
        Action onUz,
        Action onVi,
        Action onZu,
        Action<string> otherwise)
    {
        if (this == Af) onAf();
        else if (this == Sq) onSq();
        else if (this == Ar) onAr();
        else if (this == Az) onAz();
        else if (this == Bn) onBn();
        else if (this == Bg) onBg();
        else if (this == Ca) onCa();
        else if (this == ZhCn) onZhCn();
        else if (this == ZhHk) onZhHk();
        else if (this == ZhTw) onZhTw();
        else if (this == Hr) onHr();
        else if (this == Cs) onCs();
        else if (this == Da) onDa();
        else if (this == Nl) onNl();
        else if (this == En) onEn();
        else if (this == EnGb) onEnGb();
        else if (this == EnUs) onEnUs();
        else if (this == Et) onEt();
        else if (this == Fil) onFil();
        else if (this == Fi) onFi();
        else if (this == Fr) onFr();
        else if (this == Ka) onKa();
        else if (this == De) onDe();
        else if (this == El) onEl();
        else if (this == Gu) onGu();
        else if (this == Ha) onHa();
        else if (this == He) onHe();
        else if (this == Hi) onHi();
        else if (this == Hu) onHu();
        else if (this == Id) onId();
        else if (this == Ga) onGa();
        else if (this == It) onIt();
        else if (this == Ja) onJa();
        else if (this == Kn) onKn();
        else if (this == Kk) onKk();
        else if (this == RwRw) onRwRw();
        else if (this == Ko) onKo();
        else if (this == KyKg) onKyKg();
        else if (this == Lo) onLo();
        else if (this == Lv) onLv();
        else if (this == Lt) onLt();
        else if (this == Mk) onMk();
        else if (this == Ms) onMs();
        else if (this == Ml) onMl();
        else if (this == Mr) onMr();
        else if (this == Nb) onNb();
        else if (this == Fa) onFa();
        else if (this == Pl) onPl();
        else if (this == PtBr) onPtBr();
        else if (this == PtPt) onPtPt();
        else if (this == Pa) onPa();
        else if (this == Ro) onRo();
        else if (this == Ru) onRu();
        else if (this == Sr) onSr();
        else if (this == Sk) onSk();
        else if (this == Sl) onSl();
        else if (this == Es) onEs();
        else if (this == EsAr) onEsAr();
        else if (this == EsEs) onEsEs();
        else if (this == EsMx) onEsMx();
        else if (this == Sw) onSw();
        else if (this == Sv) onSv();
        else if (this == Ta) onTa();
        else if (this == Te) onTe();
        else if (this == Th) onTh();
        else if (this == Tr) onTr();
        else if (this == Uk) onUk();
        else if (this == Ur) onUr();
        else if (this == Uz) onUz();
        else if (this == Vi) onVi();
        else if (this == Zu) onZu();
        else otherwise(Value);
    }
}
