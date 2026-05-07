using System;

public class Class1
{

	public int UzunlukBul(string karakterDizisi)
	{
		int u = 0;
		foreach (char c in karakterDizisi)
			u += 1;
		return u;

	}
	public string Birlestir(string a,string b)
	{
		string sonuc="";
		foreach (char k in a)
			sonuc += k;
		sonuc += ' ';
		foreach (char k in b)
			sonuc += k;
		return sonuc;
	}
	
}
