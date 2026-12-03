var name = "Alternatif";
var age = 23;

Console.WriteLine("name değişkeninin türü :"+ name.GetType());
Console.WriteLine("age değişkeninin tipi" +age.GetType());

string? nullable = null;
Console.WriteLine("Büyük Harf:" + nullable?.ToUpper());  //'?' ifadesinden sonraki işlemi iptal eder eğer içeriği null ise ki içeriği de nulldur burda kontrol edilir ve runtime hatasından kaçılır 

Console.WriteLine("Kullanıcı Adı" + nullable);
Console.WriteLine("Yaş" + age);
Console.WriteLine("İsim: " + (nullable ??"Değer bilinmiyor null olabilir"));