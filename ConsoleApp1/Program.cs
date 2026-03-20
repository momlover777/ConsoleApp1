// dano: stroka - string | x
// find: number - uint | y
// reshenie: perevesti string v chislo 

// Parse, Convert

string input;
uint output;

input = Console.ReadLine();

output = Convert.ToUInt32(input, 2);

Console.WriteLine(output);
