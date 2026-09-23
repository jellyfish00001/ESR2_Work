﻿using ERS.Job.Util;

namespace ERS.Job.Jobs
{
    public class DemoJob : IJobBase
    {
        public async Task Run()
        {
            await test();
        }
        async Task test()
        {
            Console.WriteLine("test");
        }


    }
}
