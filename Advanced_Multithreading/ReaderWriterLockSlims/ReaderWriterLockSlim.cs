using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeAndRevision.Advanced_Multithreading.ReaderWriterLockSlims
{
    public class Demo
    {
        private readonly ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

        private int value = 100;

        public void Execute()
        {
            Read();

            Write();
        }

        private void Read()
        {
            rwLock.EnterReadLock();

            try
            {
                Console.WriteLine(value);
            }
            finally
            {
                rwLock.ExitReadLock();
            }
        }

        private void Write()
        {
            rwLock.EnterWriteLock();

            try
            {
                value += 50;

                Console.WriteLine(value);
            }
            finally
            {
                rwLock.ExitWriteLock();
            }
        }
    }
}