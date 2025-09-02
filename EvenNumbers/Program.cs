var mutex = Mutex.OpenExisting("OddEvenMutex");

for (int i = 2; i <= 10; i += 2)
{
    mutex.WaitOne();          
    Console.WriteLine(i);
    Thread.Sleep(300);
    mutex.ReleaseMutex();    
}

Console.ReadLine();