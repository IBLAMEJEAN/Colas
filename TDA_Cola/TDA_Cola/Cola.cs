using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TDA_Cola
{
  public class Cola
  {
    private int[] elementos;
    private int frente;
    private int final;
    private int tamañoMaximo;

    public Cola(int tamaño)
    {
      tamañoMaximo = tamaño;
      elementos = new int[tamañoMaximo];
      frente = -1;
      final = -1;
    }

    
    public bool Encolar(int elemento)
    {
      if (estaLlena())
      {
        return false; 
      }

      if (estaVacia())
      {
        frente = 0;
      }

      final = (final + 1) % tamañoMaximo;
      elementos[final] = elemento;
      return true;
    }


    public int Desencolar()
    {
      if (estaVacia())
      {
        throw new InvalidOperationException("La cola está vacía.");
      }

      int elementoDesencolado = elementos[frente];
      if (frente == final)
      {
        frente = -1;
        final = -1;
      }
      else
      {
        frente = (frente + 1) % tamañoMaximo;
      }
      return elementoDesencolado;
    }


    public int Peek()
    {
      if (estaVacia())
      {
        throw new InvalidOperationException("La cola está vacía.");
      }
      return elementos[frente];
    }


    public bool estaVacia()
    {
      return frente == -1;
    }


    private bool estaLlena()
    {
      return (final + 1) % tamañoMaximo == frente;
    }


    public string MostrarCola()
    {
      if (estaVacia())
      {
        return "La cola está vacía.";
      }

      string resultado = "Cola: [";
      int i = frente;
      do
      {
        resultado += elementos[i].ToString();
        if (i != final)
        {
          resultado += ", ";
        }
        i = (i + 1) % tamañoMaximo;
      } while (i != (final + 1) % tamañoMaximo);
      resultado += "]";
      return resultado;
    }
  }
}
