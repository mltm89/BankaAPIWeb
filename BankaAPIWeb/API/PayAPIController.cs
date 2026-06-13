using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BankaAPIWeb.Models;

namespace BankaAPIWeb.API
{
    
    public class PayAPIController : ApiController
    {
        BankaKoprusuEntities db = new BankaKoprusuEntities();

        public string Get(string merchandID, string merchandPassword, decimal price, string cardNumber, string Cvv, string month, string year)
        {
            if (!string.IsNullOrEmpty(merchandID))
            {
                if (merchandID.Length == 10)
                {
                    if (!string.IsNullOrEmpty(merchandPassword))
                    {
                        if (merchandPassword.Length == 8)
                        {
                            PosMusterileri pm = db.PosMusterileri.FirstOrDefault(x => x.MusteriNumarasi == merchandID && x.MusteriSifre == merchandPassword);
                            if (pm != null)
                            {
                                if (Convert.ToBoolean(pm.Durum))
                                {
                                    if (!string.IsNullOrEmpty(cardNumber))
                                    {
                                        if (!string.IsNullOrEmpty(Cvv))
                                        {
                                            if (!string.IsNullOrEmpty(month))
                                            {
                                                if (!string.IsNullOrEmpty(year))
                                                {
                                                    Kartlar k = db.Kartlar.FirstOrDefault(x => x.KartNo == cardNumber);
                                                    if (k != null)
                                                    {
                                                        if (int.TryParse(month, out int expMonth) && int.TryParse(year, out int expYear))
                                                        {
                                                            if (expYear < 100) expYear += 2000; 
                                                            int sonGun = DateTime.DaysInMonth(expYear, expMonth);
                                                            DateTime kartDate = new DateTime(expYear, expMonth, sonGun, 23, 59, 59);

                                                            if (kartDate >= DateTime.Now)
                                                            {
                                                                if (k.CVV == Cvv)
                                                                {
                                                                    if (price > 0)
                                                                    {
                                                                        Musteriler m = db.Musteriler.Find(k.Musteri_ID);
                                                                        if (m != null)
                                                                        {
                                                                            if (m.HesapBakiye >= price)
                                                                            {
                                                                                m.HesapBakiye -= price;
                                                                                pm.Bakiye += price;
                                                                                db.SaveChanges();
                                                                                return "101";
                                                                            }
                                                                            else
                                                                            {
                                                                                return "313";
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            return "600"; 
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        return "603";
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    return "602";
                                                                }
                                                            }
                                                            else
                                                            {
                                                                return "625";
                                                            }
                                                        }
                                                        else
                                                        {
                                                            return "625"; 
                                                        }
                                                    }
                                                    else
                                                    {
                                                        return "600";
                                                    }
                                                }
                                                else
                                                {
                                                    return "703";
                                                }
                                            }
                                            else
                                            {
                                                return "702";
                                            }
                                        }
                                        else
                                        {
                                            return "701";
                                        }
                                    }
                                    else
                                    {
                                        return "700";
                                    }
                                }
                                else
                                {
                                    return "903";
                                }
                            }
                            else
                            {
                                return "902";
                            }
                        }
                        else
                        {
                            return "801";
                        }
                    }
                    else
                    {
                        return "800";
                    }
                }
                else
                {
                    return "901";
                }
            }
            else
            {
                return "900";
            }
        }


    }
}
