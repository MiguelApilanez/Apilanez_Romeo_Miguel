using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class SumaTest
{

    [Test]
    public void SumaTestSimplePasses()
    {

        //Declarations

        int a = 2;
        int b = 3;

        //Actions

        int suma = a + b;

        //Asset

        Assert.AreEqual(suma, 5);


    }

    [Test]
    public void Hola()
    {

        //Declarations

        int a = 2;
        int b = 3;

        //Actions

        int suma = a + b;

        //Asset

        Assert.AreEqual(suma, 55);


    }

}
