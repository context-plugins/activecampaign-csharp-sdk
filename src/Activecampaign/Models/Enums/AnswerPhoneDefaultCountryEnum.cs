using System;
using System.Text.Json.Serialization;
using Activecampaign.Core.Enum;

namespace Activecampaign.Models.Enums;

/// <summary>
/// <list type="bullet">
///   <item><description><c>AF</c> - Afghanistan</description></item>
///   <item><description><c>AX</c> - Åland Islands</description></item>
///   <item><description><c>AL</c> - Albania</description></item>
///   <item><description><c>DZ</c> - Algeria</description></item>
///   <item><description><c>AS</c> - American Samoa</description></item>
///   <item><description><c>AD</c> - Andorra</description></item>
///   <item><description><c>AO</c> - Angola</description></item>
///   <item><description><c>AI</c> - Anguilla</description></item>
///   <item><description><c>AQ</c> - Antarctica</description></item>
///   <item><description><c>AG</c> - Antigua and Barbuda</description></item>
///   <item><description><c>AR</c> - Argentina</description></item>
///   <item><description><c>AM</c> - Armenia</description></item>
///   <item><description><c>AW</c> - Aruba</description></item>
///   <item><description><c>AU</c> - Australia</description></item>
///   <item><description><c>AT</c> - Austria</description></item>
///   <item><description><c>AZ</c> - Azerbaijan</description></item>
///   <item><description><c>BS</c> - Bahamas</description></item>
///   <item><description><c>BH</c> - Bahrain</description></item>
///   <item><description><c>BD</c> - Bangladesh</description></item>
///   <item><description><c>BB</c> - Barbados</description></item>
///   <item><description><c>BY</c> - Belarus</description></item>
///   <item><description><c>BE</c> - Belgium</description></item>
///   <item><description><c>BZ</c> - Belize</description></item>
///   <item><description><c>BJ</c> - Benin</description></item>
///   <item><description><c>BM</c> - Bermuda</description></item>
///   <item><description><c>BT</c> - Bhutan</description></item>
///   <item><description><c>BO</c> - Bolivia</description></item>
///   <item><description><c>BQ</c> - Bonaire, Sint Eustatius and Saba</description></item>
///   <item><description><c>BA</c> - Bosnia and Herzegovina</description></item>
///   <item><description><c>BW</c> - Botswana</description></item>
///   <item><description><c>BV</c> - Bouvet Island</description></item>
///   <item><description><c>BR</c> - Brazil</description></item>
///   <item><description><c>IO</c> - British Indian Ocean Territory</description></item>
///   <item><description><c>BN</c> - Brunei</description></item>
///   <item><description><c>BG</c> - Bulgaria</description></item>
///   <item><description><c>BF</c> - Burkina Faso</description></item>
///   <item><description><c>BI</c> - Burundi</description></item>
///   <item><description><c>CV</c> - Cabo Verde</description></item>
///   <item><description><c>KH</c> - Cambodia</description></item>
///   <item><description><c>CM</c> - Cameroon</description></item>
///   <item><description><c>CA</c> - Canada</description></item>
///   <item><description><c>KY</c> - Cayman Islands</description></item>
///   <item><description><c>CF</c> - Central African Republic</description></item>
///   <item><description><c>TD</c> - Chad</description></item>
///   <item><description><c>CL</c> - Chile</description></item>
///   <item><description><c>CN</c> - China</description></item>
///   <item><description><c>CX</c> - Christmas Island</description></item>
///   <item><description><c>CC</c> - Cocos (Keeling) Islands</description></item>
///   <item><description><c>CO</c> - Colombia</description></item>
///   <item><description><c>KM</c> - Comoros</description></item>
///   <item><description><c>CG</c> - Congo</description></item>
///   <item><description><c>CD</c> - Congo (the Democratic Republic of the)</description></item>
///   <item><description><c>CK</c> - Cook Islands</description></item>
///   <item><description><c>CR</c> - Costa Rica</description></item>
///   <item><description><c>CI</c> - Côte d'Ivoire</description></item>
///   <item><description><c>HR</c> - Croatia</description></item>
///   <item><description><c>CU</c> - Cuba</description></item>
///   <item><description><c>CW</c> - Curaçao</description></item>
///   <item><description><c>CY</c> - Cyprus</description></item>
///   <item><description><c>CZ</c> - Czechia</description></item>
///   <item><description><c>DK</c> - Denmark</description></item>
///   <item><description><c>DJ</c> - Djibouti</description></item>
///   <item><description><c>DM</c> - Dominica</description></item>
///   <item><description><c>DO</c> - Dominican Republic</description></item>
///   <item><description><c>EC</c> - Ecuador</description></item>
///   <item><description><c>EG</c> - Egypt</description></item>
///   <item><description><c>SV</c> - El Salvador</description></item>
///   <item><description><c>GQ</c> - Equatorial Guinea</description></item>
///   <item><description><c>ER</c> - Eritrea</description></item>
///   <item><description><c>EE</c> - Estonia</description></item>
///   <item><description><c>SZ</c> - Eswatini</description></item>
///   <item><description><c>ET</c> - Ethiopia</description></item>
///   <item><description><c>FK</c> - Falkland Islands (Malvinas)</description></item>
///   <item><description><c>FO</c> - Faroe Islands</description></item>
///   <item><description><c>FJ</c> - Fiji</description></item>
///   <item><description><c>FI</c> - Finland</description></item>
///   <item><description><c>FR</c> - France</description></item>
///   <item><description><c>GF</c> - French Guiana</description></item>
///   <item><description><c>PF</c> - French Polynesia</description></item>
///   <item><description><c>TF</c> - French Southern Territories</description></item>
///   <item><description><c>GA</c> - Gabon</description></item>
///   <item><description><c>GM</c> - Gambia</description></item>
///   <item><description><c>GE</c> - Georgia</description></item>
///   <item><description><c>DE</c> - Germany</description></item>
///   <item><description><c>GH</c> - Ghana</description></item>
///   <item><description><c>GI</c> - Gibraltar</description></item>
///   <item><description><c>GR</c> - Greece</description></item>
///   <item><description><c>GL</c> - Greenland</description></item>
///   <item><description><c>GD</c> - Grenada</description></item>
///   <item><description><c>GP</c> - Guadeloupe</description></item>
///   <item><description><c>GU</c> - Guam</description></item>
///   <item><description><c>GT</c> - Guatemala</description></item>
///   <item><description><c>GG</c> - Guernsey</description></item>
///   <item><description><c>GN</c> - Guinea</description></item>
///   <item><description><c>GW</c> - Guinea-Bissau</description></item>
///   <item><description><c>GY</c> - Guyana</description></item>
///   <item><description><c>HT</c> - Haiti</description></item>
///   <item><description><c>HM</c> - Heard Island and McDonald Islands</description></item>
///   <item><description><c>VA</c> - Holy See</description></item>
///   <item><description><c>HN</c> - Honduras</description></item>
///   <item><description><c>HK</c> - Hong Kong</description></item>
///   <item><description><c>HU</c> - Hungary</description></item>
///   <item><description><c>IS</c> - Iceland</description></item>
///   <item><description><c>IN</c> - India</description></item>
///   <item><description><c>ID</c> - Indonesia</description></item>
///   <item><description><c>IR</c> - Iran</description></item>
///   <item><description><c>IQ</c> - Iraq</description></item>
///   <item><description><c>IE</c> - Ireland</description></item>
///   <item><description><c>IM</c> - Isle of Man</description></item>
///   <item><description><c>IL</c> - Israel</description></item>
///   <item><description><c>IT</c> - Italy</description></item>
///   <item><description><c>JM</c> - Jamaica</description></item>
///   <item><description><c>JP</c> - Japan</description></item>
///   <item><description><c>JE</c> - Jersey</description></item>
///   <item><description><c>JO</c> - Jordan</description></item>
///   <item><description><c>KZ</c> - Kazakhstan</description></item>
///   <item><description><c>KE</c> - Kenya</description></item>
///   <item><description><c>KI</c> - Kiribati</description></item>
///   <item><description><c>KW</c> - Kuwait</description></item>
///   <item><description><c>KG</c> - Kyrgyzstan</description></item>
///   <item><description><c>LA</c> - Laos</description></item>
///   <item><description><c>LV</c> - Latvia</description></item>
///   <item><description><c>LB</c> - Lebanon</description></item>
///   <item><description><c>LS</c> - Lesotho</description></item>
///   <item><description><c>LR</c> - Liberia</description></item>
///   <item><description><c>LY</c> - Libya</description></item>
///   <item><description><c>LI</c> - Liechtenstein</description></item>
///   <item><description><c>LT</c> - Lithuania</description></item>
///   <item><description><c>LU</c> - Luxembourg</description></item>
///   <item><description><c>MO</c> - Macao</description></item>
///   <item><description><c>MG</c> - Madagascar</description></item>
///   <item><description><c>MW</c> - Malawi</description></item>
///   <item><description><c>MY</c> - Malaysia</description></item>
///   <item><description><c>MV</c> - Maldives</description></item>
///   <item><description><c>ML</c> - Mali</description></item>
///   <item><description><c>MT</c> - Malta</description></item>
///   <item><description><c>MH</c> - Marshall Islands</description></item>
///   <item><description><c>MQ</c> - Martinique</description></item>
///   <item><description><c>MR</c> - Mauritania</description></item>
///   <item><description><c>MU</c> - Mauritius</description></item>
///   <item><description><c>YT</c> - Mayotte</description></item>
///   <item><description><c>MX</c> - Mexico</description></item>
///   <item><description><c>FM</c> - Micronesia</description></item>
///   <item><description><c>MD</c> - Moldova</description></item>
///   <item><description><c>MC</c> - Monaco</description></item>
///   <item><description><c>MN</c> - Mongolia</description></item>
///   <item><description><c>ME</c> - Montenegro</description></item>
///   <item><description><c>MS</c> - Montserrat</description></item>
///   <item><description><c>MA</c> - Morocco</description></item>
///   <item><description><c>MZ</c> - Mozambique</description></item>
///   <item><description><c>MM</c> - Myanmar</description></item>
///   <item><description><c>NA</c> - Namibia</description></item>
///   <item><description><c>NR</c> - Nauru</description></item>
///   <item><description><c>NP</c> - Nepal</description></item>
///   <item><description><c>NL</c> - Netherlands</description></item>
///   <item><description><c>NC</c> - New Caledonia</description></item>
///   <item><description><c>NZ</c> - New Zealand</description></item>
///   <item><description><c>NI</c> - Nicaragua</description></item>
///   <item><description><c>NE</c> - Niger</description></item>
///   <item><description><c>NG</c> - Nigeria</description></item>
///   <item><description><c>NU</c> - Niue</description></item>
///   <item><description><c>NF</c> - Norfolk Island</description></item>
///   <item><description><c>KP</c> - North Korea</description></item>
///   <item><description><c>MK</c> - North Macedonia</description></item>
///   <item><description><c>MP</c> - Northern Mariana Islands</description></item>
///   <item><description><c>NO</c> - Norway</description></item>
///   <item><description><c>OM</c> - Oman</description></item>
///   <item><description><c>PK</c> - Pakistan</description></item>
///   <item><description><c>PW</c> - Palau</description></item>
///   <item><description><c>PS</c> - Palestine, State of</description></item>
///   <item><description><c>PA</c> - Panama</description></item>
///   <item><description><c>PG</c> - Papua New Guinea</description></item>
///   <item><description><c>PY</c> - Paraguay</description></item>
///   <item><description><c>PE</c> - Peru</description></item>
///   <item><description><c>PH</c> - Philippines</description></item>
///   <item><description><c>PN</c> - Pitcairn</description></item>
///   <item><description><c>PL</c> - Poland</description></item>
///   <item><description><c>PT</c> - Portugal</description></item>
///   <item><description><c>PR</c> - Puerto Rico</description></item>
///   <item><description><c>QA</c> - Qatar</description></item>
///   <item><description><c>RE</c> - Réunion</description></item>
///   <item><description><c>RO</c> - Romania</description></item>
///   <item><description><c>RU</c> - Russia</description></item>
///   <item><description><c>RW</c> - Rwanda</description></item>
///   <item><description><c>BL</c> - Saint Barthélemy</description></item>
///   <item><description><c>SH</c> - Saint Helena, Ascension and Tristan da Cunha</description></item>
///   <item><description><c>KN</c> - Saint Kitts and Nevis</description></item>
///   <item><description><c>LC</c> - Saint Lucia</description></item>
///   <item><description><c>MF</c> - Saint Martin (French part)</description></item>
///   <item><description><c>PM</c> - Saint Pierre and Miquelon</description></item>
///   <item><description><c>VC</c> - Saint Vincent and the Grenadines</description></item>
///   <item><description><c>WS</c> - Samoa</description></item>
///   <item><description><c>SM</c> - San Marino</description></item>
///   <item><description><c>ST</c> - Sao Tome and Principe</description></item>
///   <item><description><c>SA</c> - Saudi Arabia</description></item>
///   <item><description><c>SN</c> - Senegal</description></item>
///   <item><description><c>RS</c> - Serbia</description></item>
///   <item><description><c>SC</c> - Seychelles</description></item>
///   <item><description><c>SL</c> - Sierra Leone</description></item>
///   <item><description><c>SG</c> - Singapore</description></item>
///   <item><description><c>SX</c> - Sint Maarten (Dutch part)</description></item>
///   <item><description><c>SK</c> - Slovakia</description></item>
///   <item><description><c>SI</c> - Slovenia</description></item>
///   <item><description><c>SB</c> - Solomon Islands</description></item>
///   <item><description><c>SO</c> - Somalia</description></item>
///   <item><description><c>ZA</c> - South Africa</description></item>
///   <item><description><c>GS</c> - South Georgia and the South Sandwich Islands</description></item>
///   <item><description><c>KR</c> - South Korea</description></item>
///   <item><description><c>SS</c> - South Sudan</description></item>
///   <item><description><c>ES</c> - Spain</description></item>
///   <item><description><c>LK</c> - Sri Lanka</description></item>
///   <item><description><c>SD</c> - Sudan</description></item>
///   <item><description><c>SR</c> - Suriname</description></item>
///   <item><description><c>SJ</c> - Svalbard and Jan Mayen</description></item>
///   <item><description><c>SE</c> - Sweden</description></item>
///   <item><description><c>CH</c> - Switzerland</description></item>
///   <item><description><c>SY</c> - Syria</description></item>
///   <item><description><c>TW</c> - Taiwan</description></item>
///   <item><description><c>TJ</c> - Tajikistan</description></item>
///   <item><description><c>TZ</c> - Tanzania</description></item>
///   <item><description><c>TH</c> - Thailand</description></item>
///   <item><description><c>TL</c> - Timor-Leste</description></item>
///   <item><description><c>TG</c> - Togo</description></item>
///   <item><description><c>TK</c> - Tokelau</description></item>
///   <item><description><c>TO</c> - Tonga</description></item>
///   <item><description><c>TT</c> - Trinidad and Tobago</description></item>
///   <item><description><c>TN</c> - Tunisia</description></item>
///   <item><description><c>TR</c> - Türkiye</description></item>
///   <item><description><c>TM</c> - Turkmenistan</description></item>
///   <item><description><c>TC</c> - Turks and Caicos Islands</description></item>
///   <item><description><c>TV</c> - Tuvalu</description></item>
///   <item><description><c>UG</c> - Uganda</description></item>
///   <item><description><c>UA</c> - Ukraine</description></item>
///   <item><description><c>AE</c> - United Arab Emirates</description></item>
///   <item><description><c>GB</c> - United Kingdom</description></item>
///   <item><description><c>UM</c> - United States Minor Outlying Islands</description></item>
///   <item><description><c>US</c> - United States of America</description></item>
///   <item><description><c>UY</c> - Uruguay</description></item>
///   <item><description><c>UZ</c> - Uzbekistan</description></item>
///   <item><description><c>VU</c> - Vanuatu</description></item>
///   <item><description><c>VE</c> - Venezuela</description></item>
///   <item><description><c>VN</c> - Vietnam</description></item>
///   <item><description><c>VG</c> - Virgin Islands (British)</description></item>
///   <item><description><c>VI</c> - Virgin Islands (U.S.)</description></item>
///   <item><description><c>WF</c> - Wallis and Futuna</description></item>
///   <item><description><c>EH</c> - Western Sahara</description></item>
///   <item><description><c>YE</c> - Yemen</description></item>
///   <item><description><c>ZM</c> - Zambia</description></item>
///   <item><description><c>ZW</c> - Zimbabwe</description></item>
/// </list>
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AnswerPhoneDefaultCountryEnum>))]
public sealed class AnswerPhoneDefaultCountryEnum : OpenStringEnum<AnswerPhoneDefaultCountryEnum>
{
    private AnswerPhoneDefaultCountryEnum(string value) : base(value)
    {
    }

    public static readonly AnswerPhoneDefaultCountryEnum Af = new("AF");

    public static readonly AnswerPhoneDefaultCountryEnum Ax = new("AX");

    public static readonly AnswerPhoneDefaultCountryEnum Al = new("AL");

    public static readonly AnswerPhoneDefaultCountryEnum Dz = new("DZ");

    public static readonly AnswerPhoneDefaultCountryEnum As = new("AS");

    public static readonly AnswerPhoneDefaultCountryEnum Ad = new("AD");

    public static readonly AnswerPhoneDefaultCountryEnum Ao = new("AO");

    public static readonly AnswerPhoneDefaultCountryEnum Ai = new("AI");

    public static readonly AnswerPhoneDefaultCountryEnum Aq = new("AQ");

    public static readonly AnswerPhoneDefaultCountryEnum Ag = new("AG");

    public static readonly AnswerPhoneDefaultCountryEnum Ar = new("AR");

    public static readonly AnswerPhoneDefaultCountryEnum Am = new("AM");

    public static readonly AnswerPhoneDefaultCountryEnum Aw = new("AW");

    public static readonly AnswerPhoneDefaultCountryEnum Au = new("AU");

    public static readonly AnswerPhoneDefaultCountryEnum At = new("AT");

    public static readonly AnswerPhoneDefaultCountryEnum Az = new("AZ");

    public static readonly AnswerPhoneDefaultCountryEnum Bs = new("BS");

    public static readonly AnswerPhoneDefaultCountryEnum Bh = new("BH");

    public static readonly AnswerPhoneDefaultCountryEnum Bd = new("BD");

    public static readonly AnswerPhoneDefaultCountryEnum Bb = new("BB");

    public static readonly AnswerPhoneDefaultCountryEnum By = new("BY");

    public static readonly AnswerPhoneDefaultCountryEnum Be = new("BE");

    public static readonly AnswerPhoneDefaultCountryEnum Bz = new("BZ");

    public static readonly AnswerPhoneDefaultCountryEnum Bj = new("BJ");

    public static readonly AnswerPhoneDefaultCountryEnum Bm = new("BM");

    public static readonly AnswerPhoneDefaultCountryEnum Bt = new("BT");

    public static readonly AnswerPhoneDefaultCountryEnum Bo = new("BO");

    public static readonly AnswerPhoneDefaultCountryEnum Bq = new("BQ");

    public static readonly AnswerPhoneDefaultCountryEnum Ba = new("BA");

    public static readonly AnswerPhoneDefaultCountryEnum Bw = new("BW");

    public static readonly AnswerPhoneDefaultCountryEnum Bv = new("BV");

    public static readonly AnswerPhoneDefaultCountryEnum Br = new("BR");

    public static readonly AnswerPhoneDefaultCountryEnum Io = new("IO");

    public static readonly AnswerPhoneDefaultCountryEnum Bn = new("BN");

    public static readonly AnswerPhoneDefaultCountryEnum Bg = new("BG");

    public static readonly AnswerPhoneDefaultCountryEnum Bf = new("BF");

    public static readonly AnswerPhoneDefaultCountryEnum Bi = new("BI");

    public static readonly AnswerPhoneDefaultCountryEnum Cv = new("CV");

    public static readonly AnswerPhoneDefaultCountryEnum Kh = new("KH");

    public static readonly AnswerPhoneDefaultCountryEnum Cm = new("CM");

    public static readonly AnswerPhoneDefaultCountryEnum Ca = new("CA");

    public static readonly AnswerPhoneDefaultCountryEnum Ky = new("KY");

    public static readonly AnswerPhoneDefaultCountryEnum Cf = new("CF");

    public static readonly AnswerPhoneDefaultCountryEnum Td = new("TD");

    public static readonly AnswerPhoneDefaultCountryEnum Cl = new("CL");

    public static readonly AnswerPhoneDefaultCountryEnum Cn = new("CN");

    public static readonly AnswerPhoneDefaultCountryEnum Cx = new("CX");

    public static readonly AnswerPhoneDefaultCountryEnum Cc = new("CC");

    public static readonly AnswerPhoneDefaultCountryEnum Co = new("CO");

    public static readonly AnswerPhoneDefaultCountryEnum Km = new("KM");

    public static readonly AnswerPhoneDefaultCountryEnum Cg = new("CG");

    public static readonly AnswerPhoneDefaultCountryEnum Cd = new("CD");

    public static readonly AnswerPhoneDefaultCountryEnum Ck = new("CK");

    public static readonly AnswerPhoneDefaultCountryEnum Cr = new("CR");

    public static readonly AnswerPhoneDefaultCountryEnum Ci = new("CI");

    public static readonly AnswerPhoneDefaultCountryEnum Hr = new("HR");

    public static readonly AnswerPhoneDefaultCountryEnum Cu = new("CU");

    public static readonly AnswerPhoneDefaultCountryEnum Cw = new("CW");

    public static readonly AnswerPhoneDefaultCountryEnum Cy = new("CY");

    public static readonly AnswerPhoneDefaultCountryEnum Cz = new("CZ");

    public static readonly AnswerPhoneDefaultCountryEnum Dk = new("DK");

    public static readonly AnswerPhoneDefaultCountryEnum Dj = new("DJ");

    public static readonly AnswerPhoneDefaultCountryEnum Dm = new("DM");

    public static readonly AnswerPhoneDefaultCountryEnum Do = new("DO");

    public static readonly AnswerPhoneDefaultCountryEnum Ec = new("EC");

    public static readonly AnswerPhoneDefaultCountryEnum Eg = new("EG");

    public static readonly AnswerPhoneDefaultCountryEnum Sv = new("SV");

    public static readonly AnswerPhoneDefaultCountryEnum Gq = new("GQ");

    public static readonly AnswerPhoneDefaultCountryEnum Er = new("ER");

    public static readonly AnswerPhoneDefaultCountryEnum Ee = new("EE");

    public static readonly AnswerPhoneDefaultCountryEnum Sz = new("SZ");

    public static readonly AnswerPhoneDefaultCountryEnum Et = new("ET");

    public static readonly AnswerPhoneDefaultCountryEnum Fk = new("FK");

    public static readonly AnswerPhoneDefaultCountryEnum Fo = new("FO");

    public static readonly AnswerPhoneDefaultCountryEnum Fj = new("FJ");

    public static readonly AnswerPhoneDefaultCountryEnum Fi = new("FI");

    public static readonly AnswerPhoneDefaultCountryEnum Fr = new("FR");

    public static readonly AnswerPhoneDefaultCountryEnum Gf = new("GF");

    public static readonly AnswerPhoneDefaultCountryEnum Pf = new("PF");

    public static readonly AnswerPhoneDefaultCountryEnum Tf = new("TF");

    public static readonly AnswerPhoneDefaultCountryEnum Ga = new("GA");

    public static readonly AnswerPhoneDefaultCountryEnum Gm = new("GM");

    public static readonly AnswerPhoneDefaultCountryEnum Ge = new("GE");

    public static readonly AnswerPhoneDefaultCountryEnum De = new("DE");

    public static readonly AnswerPhoneDefaultCountryEnum Gh = new("GH");

    public static readonly AnswerPhoneDefaultCountryEnum Gi = new("GI");

    public static readonly AnswerPhoneDefaultCountryEnum Gr = new("GR");

    public static readonly AnswerPhoneDefaultCountryEnum Gl = new("GL");

    public static readonly AnswerPhoneDefaultCountryEnum Gd = new("GD");

    public static readonly AnswerPhoneDefaultCountryEnum Gp = new("GP");

    public static readonly AnswerPhoneDefaultCountryEnum Gu = new("GU");

    public static readonly AnswerPhoneDefaultCountryEnum Gt = new("GT");

    public static readonly AnswerPhoneDefaultCountryEnum Gg = new("GG");

    public static readonly AnswerPhoneDefaultCountryEnum Gn = new("GN");

    public static readonly AnswerPhoneDefaultCountryEnum Gw = new("GW");

    public static readonly AnswerPhoneDefaultCountryEnum Gy = new("GY");

    public static readonly AnswerPhoneDefaultCountryEnum Ht = new("HT");

    public static readonly AnswerPhoneDefaultCountryEnum Hm = new("HM");

    public static readonly AnswerPhoneDefaultCountryEnum Va = new("VA");

    public static readonly AnswerPhoneDefaultCountryEnum Hn = new("HN");

    public static readonly AnswerPhoneDefaultCountryEnum Hk = new("HK");

    public static readonly AnswerPhoneDefaultCountryEnum Hu = new("HU");

    public static readonly AnswerPhoneDefaultCountryEnum IsMember = new("IS");

    public static readonly AnswerPhoneDefaultCountryEnum In = new("IN");

    public static readonly AnswerPhoneDefaultCountryEnum Id = new("ID");

    public static readonly AnswerPhoneDefaultCountryEnum Ir = new("IR");

    public static readonly AnswerPhoneDefaultCountryEnum Iq = new("IQ");

    public static readonly AnswerPhoneDefaultCountryEnum Ie = new("IE");

    public static readonly AnswerPhoneDefaultCountryEnum Im = new("IM");

    public static readonly AnswerPhoneDefaultCountryEnum Il = new("IL");

    public static readonly AnswerPhoneDefaultCountryEnum It = new("IT");

    public static readonly AnswerPhoneDefaultCountryEnum Jm = new("JM");

    public static readonly AnswerPhoneDefaultCountryEnum Jp = new("JP");

    public static readonly AnswerPhoneDefaultCountryEnum Je = new("JE");

    public static readonly AnswerPhoneDefaultCountryEnum Jo = new("JO");

    public static readonly AnswerPhoneDefaultCountryEnum Kz = new("KZ");

    public static readonly AnswerPhoneDefaultCountryEnum Ke = new("KE");

    public static readonly AnswerPhoneDefaultCountryEnum Ki = new("KI");

    public static readonly AnswerPhoneDefaultCountryEnum Kw = new("KW");

    public static readonly AnswerPhoneDefaultCountryEnum Kg = new("KG");

    public static readonly AnswerPhoneDefaultCountryEnum La = new("LA");

    public static readonly AnswerPhoneDefaultCountryEnum Lv = new("LV");

    public static readonly AnswerPhoneDefaultCountryEnum Lb = new("LB");

    public static readonly AnswerPhoneDefaultCountryEnum Ls = new("LS");

    public static readonly AnswerPhoneDefaultCountryEnum Lr = new("LR");

    public static readonly AnswerPhoneDefaultCountryEnum Ly = new("LY");

    public static readonly AnswerPhoneDefaultCountryEnum Li = new("LI");

    public static readonly AnswerPhoneDefaultCountryEnum Lt = new("LT");

    public static readonly AnswerPhoneDefaultCountryEnum Lu = new("LU");

    public static readonly AnswerPhoneDefaultCountryEnum Mo = new("MO");

    public static readonly AnswerPhoneDefaultCountryEnum Mg = new("MG");

    public static readonly AnswerPhoneDefaultCountryEnum Mw = new("MW");

    public static readonly AnswerPhoneDefaultCountryEnum My = new("MY");

    public static readonly AnswerPhoneDefaultCountryEnum Mv = new("MV");

    public static readonly AnswerPhoneDefaultCountryEnum Ml = new("ML");

    public static readonly AnswerPhoneDefaultCountryEnum Mt = new("MT");

    public static readonly AnswerPhoneDefaultCountryEnum Mh = new("MH");

    public static readonly AnswerPhoneDefaultCountryEnum Mq = new("MQ");

    public static readonly AnswerPhoneDefaultCountryEnum Mr = new("MR");

    public static readonly AnswerPhoneDefaultCountryEnum Mu = new("MU");

    public static readonly AnswerPhoneDefaultCountryEnum Yt = new("YT");

    public static readonly AnswerPhoneDefaultCountryEnum Mx = new("MX");

    public static readonly AnswerPhoneDefaultCountryEnum Fm = new("FM");

    public static readonly AnswerPhoneDefaultCountryEnum Md = new("MD");

    public static readonly AnswerPhoneDefaultCountryEnum Mc = new("MC");

    public static readonly AnswerPhoneDefaultCountryEnum Mn = new("MN");

    public static readonly AnswerPhoneDefaultCountryEnum Me = new("ME");

    public static readonly AnswerPhoneDefaultCountryEnum Ms = new("MS");

    public static readonly AnswerPhoneDefaultCountryEnum Ma = new("MA");

    public static readonly AnswerPhoneDefaultCountryEnum Mz = new("MZ");

    public static readonly AnswerPhoneDefaultCountryEnum Mm = new("MM");

    public static readonly AnswerPhoneDefaultCountryEnum Na = new("NA");

    public static readonly AnswerPhoneDefaultCountryEnum Nr = new("NR");

    public static readonly AnswerPhoneDefaultCountryEnum Np = new("NP");

    public static readonly AnswerPhoneDefaultCountryEnum Nl = new("NL");

    public static readonly AnswerPhoneDefaultCountryEnum Nc = new("NC");

    public static readonly AnswerPhoneDefaultCountryEnum Nz = new("NZ");

    public static readonly AnswerPhoneDefaultCountryEnum Ni = new("NI");

    public static readonly AnswerPhoneDefaultCountryEnum Ne = new("NE");

    public static readonly AnswerPhoneDefaultCountryEnum Ng = new("NG");

    public static readonly AnswerPhoneDefaultCountryEnum Nu = new("NU");

    public static readonly AnswerPhoneDefaultCountryEnum Nf = new("NF");

    public static readonly AnswerPhoneDefaultCountryEnum Kp = new("KP");

    public static readonly AnswerPhoneDefaultCountryEnum Mk = new("MK");

    public static readonly AnswerPhoneDefaultCountryEnum Mp = new("MP");

    public static readonly AnswerPhoneDefaultCountryEnum No = new("NO");

    public static readonly AnswerPhoneDefaultCountryEnum Om = new("OM");

    public static readonly AnswerPhoneDefaultCountryEnum Pk = new("PK");

    public static readonly AnswerPhoneDefaultCountryEnum Pw = new("PW");

    public static readonly AnswerPhoneDefaultCountryEnum Ps = new("PS");

    public static readonly AnswerPhoneDefaultCountryEnum Pa = new("PA");

    public static readonly AnswerPhoneDefaultCountryEnum Pg = new("PG");

    public static readonly AnswerPhoneDefaultCountryEnum Py = new("PY");

    public static readonly AnswerPhoneDefaultCountryEnum Pe = new("PE");

    public static readonly AnswerPhoneDefaultCountryEnum Ph = new("PH");

    public static readonly AnswerPhoneDefaultCountryEnum Pn = new("PN");

    public static readonly AnswerPhoneDefaultCountryEnum Pl = new("PL");

    public static readonly AnswerPhoneDefaultCountryEnum Pt = new("PT");

    public static readonly AnswerPhoneDefaultCountryEnum Pr = new("PR");

    public static readonly AnswerPhoneDefaultCountryEnum Qa = new("QA");

    public static readonly AnswerPhoneDefaultCountryEnum Re = new("RE");

    public static readonly AnswerPhoneDefaultCountryEnum Ro = new("RO");

    public static readonly AnswerPhoneDefaultCountryEnum Ru = new("RU");

    public static readonly AnswerPhoneDefaultCountryEnum Rw = new("RW");

    public static readonly AnswerPhoneDefaultCountryEnum Bl = new("BL");

    public static readonly AnswerPhoneDefaultCountryEnum Sh = new("SH");

    public static readonly AnswerPhoneDefaultCountryEnum Kn = new("KN");

    public static readonly AnswerPhoneDefaultCountryEnum Lc = new("LC");

    public static readonly AnswerPhoneDefaultCountryEnum Mf = new("MF");

    public static readonly AnswerPhoneDefaultCountryEnum Pm = new("PM");

    public static readonly AnswerPhoneDefaultCountryEnum Vc = new("VC");

    public static readonly AnswerPhoneDefaultCountryEnum Ws = new("WS");

    public static readonly AnswerPhoneDefaultCountryEnum Sm = new("SM");

    public static readonly AnswerPhoneDefaultCountryEnum St = new("ST");

    public static readonly AnswerPhoneDefaultCountryEnum Sa = new("SA");

    public static readonly AnswerPhoneDefaultCountryEnum Sn = new("SN");

    public static readonly AnswerPhoneDefaultCountryEnum Rs = new("RS");

    public static readonly AnswerPhoneDefaultCountryEnum Sc = new("SC");

    public static readonly AnswerPhoneDefaultCountryEnum Sl = new("SL");

    public static readonly AnswerPhoneDefaultCountryEnum Sg = new("SG");

    public static readonly AnswerPhoneDefaultCountryEnum Sx = new("SX");

    public static readonly AnswerPhoneDefaultCountryEnum Sk = new("SK");

    public static readonly AnswerPhoneDefaultCountryEnum Si = new("SI");

    public static readonly AnswerPhoneDefaultCountryEnum Sb = new("SB");

    public static readonly AnswerPhoneDefaultCountryEnum So = new("SO");

    public static readonly AnswerPhoneDefaultCountryEnum Za = new("ZA");

    public static readonly AnswerPhoneDefaultCountryEnum Gs = new("GS");

    public static readonly AnswerPhoneDefaultCountryEnum Kr = new("KR");

    public static readonly AnswerPhoneDefaultCountryEnum Ss = new("SS");

    public static readonly AnswerPhoneDefaultCountryEnum Es = new("ES");

    public static readonly AnswerPhoneDefaultCountryEnum Lk = new("LK");

    public static readonly AnswerPhoneDefaultCountryEnum Sd = new("SD");

    public static readonly AnswerPhoneDefaultCountryEnum Sr = new("SR");

    public static readonly AnswerPhoneDefaultCountryEnum Sj = new("SJ");

    public static readonly AnswerPhoneDefaultCountryEnum Se = new("SE");

    public static readonly AnswerPhoneDefaultCountryEnum Ch = new("CH");

    public static readonly AnswerPhoneDefaultCountryEnum Sy = new("SY");

    public static readonly AnswerPhoneDefaultCountryEnum Tw = new("TW");

    public static readonly AnswerPhoneDefaultCountryEnum Tj = new("TJ");

    public static readonly AnswerPhoneDefaultCountryEnum Tz = new("TZ");

    public static readonly AnswerPhoneDefaultCountryEnum Th = new("TH");

    public static readonly AnswerPhoneDefaultCountryEnum Tl = new("TL");

    public static readonly AnswerPhoneDefaultCountryEnum Tg = new("TG");

    public static readonly AnswerPhoneDefaultCountryEnum Tk = new("TK");

    public static readonly AnswerPhoneDefaultCountryEnum To = new("TO");

    public static readonly AnswerPhoneDefaultCountryEnum Tt = new("TT");

    public static readonly AnswerPhoneDefaultCountryEnum Tn = new("TN");

    public static readonly AnswerPhoneDefaultCountryEnum Tr = new("TR");

    public static readonly AnswerPhoneDefaultCountryEnum Tm = new("TM");

    public static readonly AnswerPhoneDefaultCountryEnum Tc = new("TC");

    public static readonly AnswerPhoneDefaultCountryEnum Tv = new("TV");

    public static readonly AnswerPhoneDefaultCountryEnum Ug = new("UG");

    public static readonly AnswerPhoneDefaultCountryEnum Ua = new("UA");

    public static readonly AnswerPhoneDefaultCountryEnum Ae = new("AE");

    public static readonly AnswerPhoneDefaultCountryEnum Gb = new("GB");

    public static readonly AnswerPhoneDefaultCountryEnum Um = new("UM");

    public static readonly AnswerPhoneDefaultCountryEnum Us = new("US");

    public static readonly AnswerPhoneDefaultCountryEnum Uy = new("UY");

    public static readonly AnswerPhoneDefaultCountryEnum Uz = new("UZ");

    public static readonly AnswerPhoneDefaultCountryEnum Vu = new("VU");

    public static readonly AnswerPhoneDefaultCountryEnum Ve = new("VE");

    public static readonly AnswerPhoneDefaultCountryEnum Vn = new("VN");

    public static readonly AnswerPhoneDefaultCountryEnum Vg = new("VG");

    public static readonly AnswerPhoneDefaultCountryEnum Vi = new("VI");

    public static readonly AnswerPhoneDefaultCountryEnum Wf = new("WF");

    public static readonly AnswerPhoneDefaultCountryEnum Eh = new("EH");

    public static readonly AnswerPhoneDefaultCountryEnum Ye = new("YE");

    public static readonly AnswerPhoneDefaultCountryEnum Zm = new("ZM");

    public static readonly AnswerPhoneDefaultCountryEnum Zw = new("ZW");

    public TResult Match<TResult>(Func<TResult> onAf,
        Func<TResult> onAx,
        Func<TResult> onAl,
        Func<TResult> onDz,
        Func<TResult> onAs,
        Func<TResult> onAd,
        Func<TResult> onAo,
        Func<TResult> onAi,
        Func<TResult> onAq,
        Func<TResult> onAg,
        Func<TResult> onAr,
        Func<TResult> onAm,
        Func<TResult> onAw,
        Func<TResult> onAu,
        Func<TResult> onAt,
        Func<TResult> onAz,
        Func<TResult> onBs,
        Func<TResult> onBh,
        Func<TResult> onBd,
        Func<TResult> onBb,
        Func<TResult> onBy,
        Func<TResult> onBe,
        Func<TResult> onBz,
        Func<TResult> onBj,
        Func<TResult> onBm,
        Func<TResult> onBt,
        Func<TResult> onBo,
        Func<TResult> onBq,
        Func<TResult> onBa,
        Func<TResult> onBw,
        Func<TResult> onBv,
        Func<TResult> onBr,
        Func<TResult> onIo,
        Func<TResult> onBn,
        Func<TResult> onBg,
        Func<TResult> onBf,
        Func<TResult> onBi,
        Func<TResult> onCv,
        Func<TResult> onKh,
        Func<TResult> onCm,
        Func<TResult> onCa,
        Func<TResult> onKy,
        Func<TResult> onCf,
        Func<TResult> onTd,
        Func<TResult> onCl,
        Func<TResult> onCn,
        Func<TResult> onCx,
        Func<TResult> onCc,
        Func<TResult> onCo,
        Func<TResult> onKm,
        Func<TResult> onCg,
        Func<TResult> onCd,
        Func<TResult> onCk,
        Func<TResult> onCr,
        Func<TResult> onCi,
        Func<TResult> onHr,
        Func<TResult> onCu,
        Func<TResult> onCw,
        Func<TResult> onCy,
        Func<TResult> onCz,
        Func<TResult> onDk,
        Func<TResult> onDj,
        Func<TResult> onDm,
        Func<TResult> onDo,
        Func<TResult> onEc,
        Func<TResult> onEg,
        Func<TResult> onSv,
        Func<TResult> onGq,
        Func<TResult> onEr,
        Func<TResult> onEe,
        Func<TResult> onSz,
        Func<TResult> onEt,
        Func<TResult> onFk,
        Func<TResult> onFo,
        Func<TResult> onFj,
        Func<TResult> onFi,
        Func<TResult> onFr,
        Func<TResult> onGf,
        Func<TResult> onPf,
        Func<TResult> onTf,
        Func<TResult> onGa,
        Func<TResult> onGm,
        Func<TResult> onGe,
        Func<TResult> onDe,
        Func<TResult> onGh,
        Func<TResult> onGi,
        Func<TResult> onGr,
        Func<TResult> onGl,
        Func<TResult> onGd,
        Func<TResult> onGp,
        Func<TResult> onGu,
        Func<TResult> onGt,
        Func<TResult> onGg,
        Func<TResult> onGn,
        Func<TResult> onGw,
        Func<TResult> onGy,
        Func<TResult> onHt,
        Func<TResult> onHm,
        Func<TResult> onVa,
        Func<TResult> onHn,
        Func<TResult> onHk,
        Func<TResult> onHu,
        Func<TResult> onIsMember,
        Func<TResult> onIn,
        Func<TResult> onId,
        Func<TResult> onIr,
        Func<TResult> onIq,
        Func<TResult> onIe,
        Func<TResult> onIm,
        Func<TResult> onIl,
        Func<TResult> onIt,
        Func<TResult> onJm,
        Func<TResult> onJp,
        Func<TResult> onJe,
        Func<TResult> onJo,
        Func<TResult> onKz,
        Func<TResult> onKe,
        Func<TResult> onKi,
        Func<TResult> onKw,
        Func<TResult> onKg,
        Func<TResult> onLa,
        Func<TResult> onLv,
        Func<TResult> onLb,
        Func<TResult> onLs,
        Func<TResult> onLr,
        Func<TResult> onLy,
        Func<TResult> onLi,
        Func<TResult> onLt,
        Func<TResult> onLu,
        Func<TResult> onMo,
        Func<TResult> onMg,
        Func<TResult> onMw,
        Func<TResult> onMy,
        Func<TResult> onMv,
        Func<TResult> onMl,
        Func<TResult> onMt,
        Func<TResult> onMh,
        Func<TResult> onMq,
        Func<TResult> onMr,
        Func<TResult> onMu,
        Func<TResult> onYt,
        Func<TResult> onMx,
        Func<TResult> onFm,
        Func<TResult> onMd,
        Func<TResult> onMc,
        Func<TResult> onMn,
        Func<TResult> onMe,
        Func<TResult> onMs,
        Func<TResult> onMa,
        Func<TResult> onMz,
        Func<TResult> onMm,
        Func<TResult> onNa,
        Func<TResult> onNr,
        Func<TResult> onNp,
        Func<TResult> onNl,
        Func<TResult> onNc,
        Func<TResult> onNz,
        Func<TResult> onNi,
        Func<TResult> onNe,
        Func<TResult> onNg,
        Func<TResult> onNu,
        Func<TResult> onNf,
        Func<TResult> onKp,
        Func<TResult> onMk,
        Func<TResult> onMp,
        Func<TResult> onNo,
        Func<TResult> onOm,
        Func<TResult> onPk,
        Func<TResult> onPw,
        Func<TResult> onPs,
        Func<TResult> onPa,
        Func<TResult> onPg,
        Func<TResult> onPy,
        Func<TResult> onPe,
        Func<TResult> onPh,
        Func<TResult> onPn,
        Func<TResult> onPl,
        Func<TResult> onPt,
        Func<TResult> onPr,
        Func<TResult> onQa,
        Func<TResult> onRe,
        Func<TResult> onRo,
        Func<TResult> onRu,
        Func<TResult> onRw,
        Func<TResult> onBl,
        Func<TResult> onSh,
        Func<TResult> onKn,
        Func<TResult> onLc,
        Func<TResult> onMf,
        Func<TResult> onPm,
        Func<TResult> onVc,
        Func<TResult> onWs,
        Func<TResult> onSm,
        Func<TResult> onSt,
        Func<TResult> onSa,
        Func<TResult> onSn,
        Func<TResult> onRs,
        Func<TResult> onSc,
        Func<TResult> onSl,
        Func<TResult> onSg,
        Func<TResult> onSx,
        Func<TResult> onSk,
        Func<TResult> onSi,
        Func<TResult> onSb,
        Func<TResult> onSo,
        Func<TResult> onZa,
        Func<TResult> onGs,
        Func<TResult> onKr,
        Func<TResult> onSs,
        Func<TResult> onEs,
        Func<TResult> onLk,
        Func<TResult> onSd,
        Func<TResult> onSr,
        Func<TResult> onSj,
        Func<TResult> onSe,
        Func<TResult> onCh,
        Func<TResult> onSy,
        Func<TResult> onTw,
        Func<TResult> onTj,
        Func<TResult> onTz,
        Func<TResult> onTh,
        Func<TResult> onTl,
        Func<TResult> onTg,
        Func<TResult> onTk,
        Func<TResult> onTo,
        Func<TResult> onTt,
        Func<TResult> onTn,
        Func<TResult> onTr,
        Func<TResult> onTm,
        Func<TResult> onTc,
        Func<TResult> onTv,
        Func<TResult> onUg,
        Func<TResult> onUa,
        Func<TResult> onAe,
        Func<TResult> onGb,
        Func<TResult> onUm,
        Func<TResult> onUs,
        Func<TResult> onUy,
        Func<TResult> onUz,
        Func<TResult> onVu,
        Func<TResult> onVe,
        Func<TResult> onVn,
        Func<TResult> onVg,
        Func<TResult> onVi,
        Func<TResult> onWf,
        Func<TResult> onEh,
        Func<TResult> onYe,
        Func<TResult> onZm,
        Func<TResult> onZw,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Af => onAf(),
            _ when this == Ax => onAx(),
            _ when this == Al => onAl(),
            _ when this == Dz => onDz(),
            _ when this == As => onAs(),
            _ when this == Ad => onAd(),
            _ when this == Ao => onAo(),
            _ when this == Ai => onAi(),
            _ when this == Aq => onAq(),
            _ when this == Ag => onAg(),
            _ when this == Ar => onAr(),
            _ when this == Am => onAm(),
            _ when this == Aw => onAw(),
            _ when this == Au => onAu(),
            _ when this == At => onAt(),
            _ when this == Az => onAz(),
            _ when this == Bs => onBs(),
            _ when this == Bh => onBh(),
            _ when this == Bd => onBd(),
            _ when this == Bb => onBb(),
            _ when this == By => onBy(),
            _ when this == Be => onBe(),
            _ when this == Bz => onBz(),
            _ when this == Bj => onBj(),
            _ when this == Bm => onBm(),
            _ when this == Bt => onBt(),
            _ when this == Bo => onBo(),
            _ when this == Bq => onBq(),
            _ when this == Ba => onBa(),
            _ when this == Bw => onBw(),
            _ when this == Bv => onBv(),
            _ when this == Br => onBr(),
            _ when this == Io => onIo(),
            _ when this == Bn => onBn(),
            _ when this == Bg => onBg(),
            _ when this == Bf => onBf(),
            _ when this == Bi => onBi(),
            _ when this == Cv => onCv(),
            _ when this == Kh => onKh(),
            _ when this == Cm => onCm(),
            _ when this == Ca => onCa(),
            _ when this == Ky => onKy(),
            _ when this == Cf => onCf(),
            _ when this == Td => onTd(),
            _ when this == Cl => onCl(),
            _ when this == Cn => onCn(),
            _ when this == Cx => onCx(),
            _ when this == Cc => onCc(),
            _ when this == Co => onCo(),
            _ when this == Km => onKm(),
            _ when this == Cg => onCg(),
            _ when this == Cd => onCd(),
            _ when this == Ck => onCk(),
            _ when this == Cr => onCr(),
            _ when this == Ci => onCi(),
            _ when this == Hr => onHr(),
            _ when this == Cu => onCu(),
            _ when this == Cw => onCw(),
            _ when this == Cy => onCy(),
            _ when this == Cz => onCz(),
            _ when this == Dk => onDk(),
            _ when this == Dj => onDj(),
            _ when this == Dm => onDm(),
            _ when this == Do => onDo(),
            _ when this == Ec => onEc(),
            _ when this == Eg => onEg(),
            _ when this == Sv => onSv(),
            _ when this == Gq => onGq(),
            _ when this == Er => onEr(),
            _ when this == Ee => onEe(),
            _ when this == Sz => onSz(),
            _ when this == Et => onEt(),
            _ when this == Fk => onFk(),
            _ when this == Fo => onFo(),
            _ when this == Fj => onFj(),
            _ when this == Fi => onFi(),
            _ when this == Fr => onFr(),
            _ when this == Gf => onGf(),
            _ when this == Pf => onPf(),
            _ when this == Tf => onTf(),
            _ when this == Ga => onGa(),
            _ when this == Gm => onGm(),
            _ when this == Ge => onGe(),
            _ when this == De => onDe(),
            _ when this == Gh => onGh(),
            _ when this == Gi => onGi(),
            _ when this == Gr => onGr(),
            _ when this == Gl => onGl(),
            _ when this == Gd => onGd(),
            _ when this == Gp => onGp(),
            _ when this == Gu => onGu(),
            _ when this == Gt => onGt(),
            _ when this == Gg => onGg(),
            _ when this == Gn => onGn(),
            _ when this == Gw => onGw(),
            _ when this == Gy => onGy(),
            _ when this == Ht => onHt(),
            _ when this == Hm => onHm(),
            _ when this == Va => onVa(),
            _ when this == Hn => onHn(),
            _ when this == Hk => onHk(),
            _ when this == Hu => onHu(),
            _ when this == IsMember => onIsMember(),
            _ when this == In => onIn(),
            _ when this == Id => onId(),
            _ when this == Ir => onIr(),
            _ when this == Iq => onIq(),
            _ when this == Ie => onIe(),
            _ when this == Im => onIm(),
            _ when this == Il => onIl(),
            _ when this == It => onIt(),
            _ when this == Jm => onJm(),
            _ when this == Jp => onJp(),
            _ when this == Je => onJe(),
            _ when this == Jo => onJo(),
            _ when this == Kz => onKz(),
            _ when this == Ke => onKe(),
            _ when this == Ki => onKi(),
            _ when this == Kw => onKw(),
            _ when this == Kg => onKg(),
            _ when this == La => onLa(),
            _ when this == Lv => onLv(),
            _ when this == Lb => onLb(),
            _ when this == Ls => onLs(),
            _ when this == Lr => onLr(),
            _ when this == Ly => onLy(),
            _ when this == Li => onLi(),
            _ when this == Lt => onLt(),
            _ when this == Lu => onLu(),
            _ when this == Mo => onMo(),
            _ when this == Mg => onMg(),
            _ when this == Mw => onMw(),
            _ when this == My => onMy(),
            _ when this == Mv => onMv(),
            _ when this == Ml => onMl(),
            _ when this == Mt => onMt(),
            _ when this == Mh => onMh(),
            _ when this == Mq => onMq(),
            _ when this == Mr => onMr(),
            _ when this == Mu => onMu(),
            _ when this == Yt => onYt(),
            _ when this == Mx => onMx(),
            _ when this == Fm => onFm(),
            _ when this == Md => onMd(),
            _ when this == Mc => onMc(),
            _ when this == Mn => onMn(),
            _ when this == Me => onMe(),
            _ when this == Ms => onMs(),
            _ when this == Ma => onMa(),
            _ when this == Mz => onMz(),
            _ when this == Mm => onMm(),
            _ when this == Na => onNa(),
            _ when this == Nr => onNr(),
            _ when this == Np => onNp(),
            _ when this == Nl => onNl(),
            _ when this == Nc => onNc(),
            _ when this == Nz => onNz(),
            _ when this == Ni => onNi(),
            _ when this == Ne => onNe(),
            _ when this == Ng => onNg(),
            _ when this == Nu => onNu(),
            _ when this == Nf => onNf(),
            _ when this == Kp => onKp(),
            _ when this == Mk => onMk(),
            _ when this == Mp => onMp(),
            _ when this == No => onNo(),
            _ when this == Om => onOm(),
            _ when this == Pk => onPk(),
            _ when this == Pw => onPw(),
            _ when this == Ps => onPs(),
            _ when this == Pa => onPa(),
            _ when this == Pg => onPg(),
            _ when this == Py => onPy(),
            _ when this == Pe => onPe(),
            _ when this == Ph => onPh(),
            _ when this == Pn => onPn(),
            _ when this == Pl => onPl(),
            _ when this == Pt => onPt(),
            _ when this == Pr => onPr(),
            _ when this == Qa => onQa(),
            _ when this == Re => onRe(),
            _ when this == Ro => onRo(),
            _ when this == Ru => onRu(),
            _ when this == Rw => onRw(),
            _ when this == Bl => onBl(),
            _ when this == Sh => onSh(),
            _ when this == Kn => onKn(),
            _ when this == Lc => onLc(),
            _ when this == Mf => onMf(),
            _ when this == Pm => onPm(),
            _ when this == Vc => onVc(),
            _ when this == Ws => onWs(),
            _ when this == Sm => onSm(),
            _ when this == St => onSt(),
            _ when this == Sa => onSa(),
            _ when this == Sn => onSn(),
            _ when this == Rs => onRs(),
            _ when this == Sc => onSc(),
            _ when this == Sl => onSl(),
            _ when this == Sg => onSg(),
            _ when this == Sx => onSx(),
            _ when this == Sk => onSk(),
            _ when this == Si => onSi(),
            _ when this == Sb => onSb(),
            _ when this == So => onSo(),
            _ when this == Za => onZa(),
            _ when this == Gs => onGs(),
            _ when this == Kr => onKr(),
            _ when this == Ss => onSs(),
            _ when this == Es => onEs(),
            _ when this == Lk => onLk(),
            _ when this == Sd => onSd(),
            _ when this == Sr => onSr(),
            _ when this == Sj => onSj(),
            _ when this == Se => onSe(),
            _ when this == Ch => onCh(),
            _ when this == Sy => onSy(),
            _ when this == Tw => onTw(),
            _ when this == Tj => onTj(),
            _ when this == Tz => onTz(),
            _ when this == Th => onTh(),
            _ when this == Tl => onTl(),
            _ when this == Tg => onTg(),
            _ when this == Tk => onTk(),
            _ when this == To => onTo(),
            _ when this == Tt => onTt(),
            _ when this == Tn => onTn(),
            _ when this == Tr => onTr(),
            _ when this == Tm => onTm(),
            _ when this == Tc => onTc(),
            _ when this == Tv => onTv(),
            _ when this == Ug => onUg(),
            _ when this == Ua => onUa(),
            _ when this == Ae => onAe(),
            _ when this == Gb => onGb(),
            _ when this == Um => onUm(),
            _ when this == Us => onUs(),
            _ when this == Uy => onUy(),
            _ when this == Uz => onUz(),
            _ when this == Vu => onVu(),
            _ when this == Ve => onVe(),
            _ when this == Vn => onVn(),
            _ when this == Vg => onVg(),
            _ when this == Vi => onVi(),
            _ when this == Wf => onWf(),
            _ when this == Eh => onEh(),
            _ when this == Ye => onYe(),
            _ when this == Zm => onZm(),
            _ when this == Zw => onZw(),
            _ => otherwise(Value)
        };

    public void Match(Action onAf,
        Action onAx,
        Action onAl,
        Action onDz,
        Action onAs,
        Action onAd,
        Action onAo,
        Action onAi,
        Action onAq,
        Action onAg,
        Action onAr,
        Action onAm,
        Action onAw,
        Action onAu,
        Action onAt,
        Action onAz,
        Action onBs,
        Action onBh,
        Action onBd,
        Action onBb,
        Action onBy,
        Action onBe,
        Action onBz,
        Action onBj,
        Action onBm,
        Action onBt,
        Action onBo,
        Action onBq,
        Action onBa,
        Action onBw,
        Action onBv,
        Action onBr,
        Action onIo,
        Action onBn,
        Action onBg,
        Action onBf,
        Action onBi,
        Action onCv,
        Action onKh,
        Action onCm,
        Action onCa,
        Action onKy,
        Action onCf,
        Action onTd,
        Action onCl,
        Action onCn,
        Action onCx,
        Action onCc,
        Action onCo,
        Action onKm,
        Action onCg,
        Action onCd,
        Action onCk,
        Action onCr,
        Action onCi,
        Action onHr,
        Action onCu,
        Action onCw,
        Action onCy,
        Action onCz,
        Action onDk,
        Action onDj,
        Action onDm,
        Action onDo,
        Action onEc,
        Action onEg,
        Action onSv,
        Action onGq,
        Action onEr,
        Action onEe,
        Action onSz,
        Action onEt,
        Action onFk,
        Action onFo,
        Action onFj,
        Action onFi,
        Action onFr,
        Action onGf,
        Action onPf,
        Action onTf,
        Action onGa,
        Action onGm,
        Action onGe,
        Action onDe,
        Action onGh,
        Action onGi,
        Action onGr,
        Action onGl,
        Action onGd,
        Action onGp,
        Action onGu,
        Action onGt,
        Action onGg,
        Action onGn,
        Action onGw,
        Action onGy,
        Action onHt,
        Action onHm,
        Action onVa,
        Action onHn,
        Action onHk,
        Action onHu,
        Action onIsMember,
        Action onIn,
        Action onId,
        Action onIr,
        Action onIq,
        Action onIe,
        Action onIm,
        Action onIl,
        Action onIt,
        Action onJm,
        Action onJp,
        Action onJe,
        Action onJo,
        Action onKz,
        Action onKe,
        Action onKi,
        Action onKw,
        Action onKg,
        Action onLa,
        Action onLv,
        Action onLb,
        Action onLs,
        Action onLr,
        Action onLy,
        Action onLi,
        Action onLt,
        Action onLu,
        Action onMo,
        Action onMg,
        Action onMw,
        Action onMy,
        Action onMv,
        Action onMl,
        Action onMt,
        Action onMh,
        Action onMq,
        Action onMr,
        Action onMu,
        Action onYt,
        Action onMx,
        Action onFm,
        Action onMd,
        Action onMc,
        Action onMn,
        Action onMe,
        Action onMs,
        Action onMa,
        Action onMz,
        Action onMm,
        Action onNa,
        Action onNr,
        Action onNp,
        Action onNl,
        Action onNc,
        Action onNz,
        Action onNi,
        Action onNe,
        Action onNg,
        Action onNu,
        Action onNf,
        Action onKp,
        Action onMk,
        Action onMp,
        Action onNo,
        Action onOm,
        Action onPk,
        Action onPw,
        Action onPs,
        Action onPa,
        Action onPg,
        Action onPy,
        Action onPe,
        Action onPh,
        Action onPn,
        Action onPl,
        Action onPt,
        Action onPr,
        Action onQa,
        Action onRe,
        Action onRo,
        Action onRu,
        Action onRw,
        Action onBl,
        Action onSh,
        Action onKn,
        Action onLc,
        Action onMf,
        Action onPm,
        Action onVc,
        Action onWs,
        Action onSm,
        Action onSt,
        Action onSa,
        Action onSn,
        Action onRs,
        Action onSc,
        Action onSl,
        Action onSg,
        Action onSx,
        Action onSk,
        Action onSi,
        Action onSb,
        Action onSo,
        Action onZa,
        Action onGs,
        Action onKr,
        Action onSs,
        Action onEs,
        Action onLk,
        Action onSd,
        Action onSr,
        Action onSj,
        Action onSe,
        Action onCh,
        Action onSy,
        Action onTw,
        Action onTj,
        Action onTz,
        Action onTh,
        Action onTl,
        Action onTg,
        Action onTk,
        Action onTo,
        Action onTt,
        Action onTn,
        Action onTr,
        Action onTm,
        Action onTc,
        Action onTv,
        Action onUg,
        Action onUa,
        Action onAe,
        Action onGb,
        Action onUm,
        Action onUs,
        Action onUy,
        Action onUz,
        Action onVu,
        Action onVe,
        Action onVn,
        Action onVg,
        Action onVi,
        Action onWf,
        Action onEh,
        Action onYe,
        Action onZm,
        Action onZw,
        Action<string> otherwise)
    {
        if (this == Af) onAf();
        else if (this == Ax) onAx();
        else if (this == Al) onAl();
        else if (this == Dz) onDz();
        else if (this == As) onAs();
        else if (this == Ad) onAd();
        else if (this == Ao) onAo();
        else if (this == Ai) onAi();
        else if (this == Aq) onAq();
        else if (this == Ag) onAg();
        else if (this == Ar) onAr();
        else if (this == Am) onAm();
        else if (this == Aw) onAw();
        else if (this == Au) onAu();
        else if (this == At) onAt();
        else if (this == Az) onAz();
        else if (this == Bs) onBs();
        else if (this == Bh) onBh();
        else if (this == Bd) onBd();
        else if (this == Bb) onBb();
        else if (this == By) onBy();
        else if (this == Be) onBe();
        else if (this == Bz) onBz();
        else if (this == Bj) onBj();
        else if (this == Bm) onBm();
        else if (this == Bt) onBt();
        else if (this == Bo) onBo();
        else if (this == Bq) onBq();
        else if (this == Ba) onBa();
        else if (this == Bw) onBw();
        else if (this == Bv) onBv();
        else if (this == Br) onBr();
        else if (this == Io) onIo();
        else if (this == Bn) onBn();
        else if (this == Bg) onBg();
        else if (this == Bf) onBf();
        else if (this == Bi) onBi();
        else if (this == Cv) onCv();
        else if (this == Kh) onKh();
        else if (this == Cm) onCm();
        else if (this == Ca) onCa();
        else if (this == Ky) onKy();
        else if (this == Cf) onCf();
        else if (this == Td) onTd();
        else if (this == Cl) onCl();
        else if (this == Cn) onCn();
        else if (this == Cx) onCx();
        else if (this == Cc) onCc();
        else if (this == Co) onCo();
        else if (this == Km) onKm();
        else if (this == Cg) onCg();
        else if (this == Cd) onCd();
        else if (this == Ck) onCk();
        else if (this == Cr) onCr();
        else if (this == Ci) onCi();
        else if (this == Hr) onHr();
        else if (this == Cu) onCu();
        else if (this == Cw) onCw();
        else if (this == Cy) onCy();
        else if (this == Cz) onCz();
        else if (this == Dk) onDk();
        else if (this == Dj) onDj();
        else if (this == Dm) onDm();
        else if (this == Do) onDo();
        else if (this == Ec) onEc();
        else if (this == Eg) onEg();
        else if (this == Sv) onSv();
        else if (this == Gq) onGq();
        else if (this == Er) onEr();
        else if (this == Ee) onEe();
        else if (this == Sz) onSz();
        else if (this == Et) onEt();
        else if (this == Fk) onFk();
        else if (this == Fo) onFo();
        else if (this == Fj) onFj();
        else if (this == Fi) onFi();
        else if (this == Fr) onFr();
        else if (this == Gf) onGf();
        else if (this == Pf) onPf();
        else if (this == Tf) onTf();
        else if (this == Ga) onGa();
        else if (this == Gm) onGm();
        else if (this == Ge) onGe();
        else if (this == De) onDe();
        else if (this == Gh) onGh();
        else if (this == Gi) onGi();
        else if (this == Gr) onGr();
        else if (this == Gl) onGl();
        else if (this == Gd) onGd();
        else if (this == Gp) onGp();
        else if (this == Gu) onGu();
        else if (this == Gt) onGt();
        else if (this == Gg) onGg();
        else if (this == Gn) onGn();
        else if (this == Gw) onGw();
        else if (this == Gy) onGy();
        else if (this == Ht) onHt();
        else if (this == Hm) onHm();
        else if (this == Va) onVa();
        else if (this == Hn) onHn();
        else if (this == Hk) onHk();
        else if (this == Hu) onHu();
        else if (this == IsMember) onIsMember();
        else if (this == In) onIn();
        else if (this == Id) onId();
        else if (this == Ir) onIr();
        else if (this == Iq) onIq();
        else if (this == Ie) onIe();
        else if (this == Im) onIm();
        else if (this == Il) onIl();
        else if (this == It) onIt();
        else if (this == Jm) onJm();
        else if (this == Jp) onJp();
        else if (this == Je) onJe();
        else if (this == Jo) onJo();
        else if (this == Kz) onKz();
        else if (this == Ke) onKe();
        else if (this == Ki) onKi();
        else if (this == Kw) onKw();
        else if (this == Kg) onKg();
        else if (this == La) onLa();
        else if (this == Lv) onLv();
        else if (this == Lb) onLb();
        else if (this == Ls) onLs();
        else if (this == Lr) onLr();
        else if (this == Ly) onLy();
        else if (this == Li) onLi();
        else if (this == Lt) onLt();
        else if (this == Lu) onLu();
        else if (this == Mo) onMo();
        else if (this == Mg) onMg();
        else if (this == Mw) onMw();
        else if (this == My) onMy();
        else if (this == Mv) onMv();
        else if (this == Ml) onMl();
        else if (this == Mt) onMt();
        else if (this == Mh) onMh();
        else if (this == Mq) onMq();
        else if (this == Mr) onMr();
        else if (this == Mu) onMu();
        else if (this == Yt) onYt();
        else if (this == Mx) onMx();
        else if (this == Fm) onFm();
        else if (this == Md) onMd();
        else if (this == Mc) onMc();
        else if (this == Mn) onMn();
        else if (this == Me) onMe();
        else if (this == Ms) onMs();
        else if (this == Ma) onMa();
        else if (this == Mz) onMz();
        else if (this == Mm) onMm();
        else if (this == Na) onNa();
        else if (this == Nr) onNr();
        else if (this == Np) onNp();
        else if (this == Nl) onNl();
        else if (this == Nc) onNc();
        else if (this == Nz) onNz();
        else if (this == Ni) onNi();
        else if (this == Ne) onNe();
        else if (this == Ng) onNg();
        else if (this == Nu) onNu();
        else if (this == Nf) onNf();
        else if (this == Kp) onKp();
        else if (this == Mk) onMk();
        else if (this == Mp) onMp();
        else if (this == No) onNo();
        else if (this == Om) onOm();
        else if (this == Pk) onPk();
        else if (this == Pw) onPw();
        else if (this == Ps) onPs();
        else if (this == Pa) onPa();
        else if (this == Pg) onPg();
        else if (this == Py) onPy();
        else if (this == Pe) onPe();
        else if (this == Ph) onPh();
        else if (this == Pn) onPn();
        else if (this == Pl) onPl();
        else if (this == Pt) onPt();
        else if (this == Pr) onPr();
        else if (this == Qa) onQa();
        else if (this == Re) onRe();
        else if (this == Ro) onRo();
        else if (this == Ru) onRu();
        else if (this == Rw) onRw();
        else if (this == Bl) onBl();
        else if (this == Sh) onSh();
        else if (this == Kn) onKn();
        else if (this == Lc) onLc();
        else if (this == Mf) onMf();
        else if (this == Pm) onPm();
        else if (this == Vc) onVc();
        else if (this == Ws) onWs();
        else if (this == Sm) onSm();
        else if (this == St) onSt();
        else if (this == Sa) onSa();
        else if (this == Sn) onSn();
        else if (this == Rs) onRs();
        else if (this == Sc) onSc();
        else if (this == Sl) onSl();
        else if (this == Sg) onSg();
        else if (this == Sx) onSx();
        else if (this == Sk) onSk();
        else if (this == Si) onSi();
        else if (this == Sb) onSb();
        else if (this == So) onSo();
        else if (this == Za) onZa();
        else if (this == Gs) onGs();
        else if (this == Kr) onKr();
        else if (this == Ss) onSs();
        else if (this == Es) onEs();
        else if (this == Lk) onLk();
        else if (this == Sd) onSd();
        else if (this == Sr) onSr();
        else if (this == Sj) onSj();
        else if (this == Se) onSe();
        else if (this == Ch) onCh();
        else if (this == Sy) onSy();
        else if (this == Tw) onTw();
        else if (this == Tj) onTj();
        else if (this == Tz) onTz();
        else if (this == Th) onTh();
        else if (this == Tl) onTl();
        else if (this == Tg) onTg();
        else if (this == Tk) onTk();
        else if (this == To) onTo();
        else if (this == Tt) onTt();
        else if (this == Tn) onTn();
        else if (this == Tr) onTr();
        else if (this == Tm) onTm();
        else if (this == Tc) onTc();
        else if (this == Tv) onTv();
        else if (this == Ug) onUg();
        else if (this == Ua) onUa();
        else if (this == Ae) onAe();
        else if (this == Gb) onGb();
        else if (this == Um) onUm();
        else if (this == Us) onUs();
        else if (this == Uy) onUy();
        else if (this == Uz) onUz();
        else if (this == Vu) onVu();
        else if (this == Ve) onVe();
        else if (this == Vn) onVn();
        else if (this == Vg) onVg();
        else if (this == Vi) onVi();
        else if (this == Wf) onWf();
        else if (this == Eh) onEh();
        else if (this == Ye) onYe();
        else if (this == Zm) onZm();
        else if (this == Zw) onZw();
        else otherwise(Value);
    }
}
