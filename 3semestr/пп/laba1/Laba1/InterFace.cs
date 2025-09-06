using System;
namespace lab1
{
    public interface InterFaceF
    {
        int prop { get; set; }
        void Method();
        event EventHandler EventInter;
       int this[int i] { get; set; }
    }
}