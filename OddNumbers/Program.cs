var mutex = new Mutex(true, "OddEvenMutex");

for (int i = 1; i <= 9; i += 2)
{
    Console.WriteLine(i);
    Thread.Sleep(300);

    mutex.ReleaseMutex();     
    mutex.WaitOne();          
}

Console.ReadLine();
