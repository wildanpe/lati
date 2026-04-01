
Siswa siswaobj = new Siswa("soen", "soen@gmail.com", "12345", "siswa","XPG1");
Guru guruobj = new Guru("aosl", "aosl@gmail.com", "678910", "guru","Matematika");

public class User
{
    public string nama;
    public string email;
    public string password;
    public string role;

    public User(string nama, string email, string password, string role)
    {
        this.nama = nama;
        this.email = email;
        this.password = password;
        this.role = role;
    }

    public void TampilkanInfo()
    {
        Console.WriteLine($"Nama: {nama} | Role: {role}");
    }
}
class Siswa : User
{
    public string ClassName;

    public Siswa(string nama, string email, string password, string role, string className) : base(nama, email, password, role)
    {
        className = className;
    }
    public void SumbitTugas(string nama, string className)
    {
        Console.WriteLine($"{nama} dari kelas {className} sudah mengumpulkan tugas");
    }
}

class Guru : User
{
    public string Maple;

    public Guru(string nama, string email, string password, string role, string maple) : base(nama, email, password, role)
    {
        maple = maple;
    }
    public void NilaiTugas()
    {
        Console.WriteLine($"Guru{nama} telah menilai tugas{Maple}");
    }
}



