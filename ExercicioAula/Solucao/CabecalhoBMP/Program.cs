using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Collections;

namespace CabecalhoBMP
{
    class Program
    {
        static int converteBinDec(String _s)
        {
            BitArray original = new BitArray(Encoding.Default.GetBytes(_s));
            String binario = "";
            
            for (int i = original.Count - 1; i >= 0; i--) binario += Convert.ToInt32(original[i]);
            return Convert.ToInt32(binario,2);
        }
        static void Main(string[] args)
        {
            FileStream infile, outfile;
            String cabecarq = "";
            int contador=0;
            String aux = "";

            infile = new System.IO.FileStream("imagem.bmp",FileMode.Open,FileAccess.Read);
            outfile = new System.IO.FileStream("imagem2.bmz", FileMode.Create, FileAccess.Write);

            for (int i = 0; i < 54; ++i) cabecarq += (char)infile.ReadByte();



            CabecalhoArquivo.tipo = cabecarq.Substring(0, 2);
            CabecalhoArquivo.tamarquivo = converteBinDec(cabecarq.Substring(2, 4));
            CabecalhoArquivo.reservado1 = cabecarq.Substring(6, 2);
            CabecalhoArquivo.reservado2 = cabecarq.Substring(8, 2);
            CabecalhoArquivo.tamcabec = converteBinDec(cabecarq.Substring(10, 4));
            infile.Position = 0;

            for (int i = 0; i < CabecalhoArquivo.tamcabec; i++)
            {
                outfile.WriteByte((byte)infile.ReadByte());
            } 


            Console.WriteLine("Tipo = " + CabecalhoArquivo.tipo);
            Console.WriteLine("Tamanho Arquivo = " + CabecalhoArquivo.tamarquivo + " bytes ou " + (float)CabecalhoArquivo.tamarquivo / 1024 + " KB.");
            Console.WriteLine("Reservado1 = " + CabecalhoArquivo.reservado1);
            Console.WriteLine("Reservado2 = " + CabecalhoArquivo.reservado2);
            Console.WriteLine("Tamanho Cabeçalho = " + CabecalhoArquivo.tamcabec + " bytes.");
            Console.WriteLine("Tamanho da Imagem = " + (CabecalhoArquivo.tamarquivo - CabecalhoArquivo.tamcabec) + " bytes.");

           

            CabecalhoArquivo.biSize = converteBinDec(cabecarq.Substring(14, 4));
            CabecalhoArquivo.biWidth = converteBinDec(cabecarq.Substring(18, 4));
            CabecalhoArquivo.biHeight = converteBinDec(cabecarq.Substring(22, 4));
            CabecalhoArquivo.biPlanes = converteBinDec(cabecarq.Substring(26, 2));
            CabecalhoArquivo.biBitCount= converteBinDec(cabecarq.Substring(28, 2));
            CabecalhoArquivo.biCompression= converteBinDec(cabecarq.Substring(30, 4));
            CabecalhoArquivo.biSizeImage = converteBinDec(cabecarq.Substring(34, 4));
            CabecalhoArquivo.biXPPMeter= converteBinDec(cabecarq.Substring(38, 4));
            CabecalhoArquivo.biYPPMeter  = converteBinDec(cabecarq.Substring(42, 4));
            CabecalhoArquivo.biClrUsed = converteBinDec(cabecarq.Substring(46, 4));
            CabecalhoArquivo.biClrImpor = converteBinDec(cabecarq.Substring(50, 4));

            Console.WriteLine("Tamanho = " + CabecalhoArquivo.biSize + " bytes");
            Console.WriteLine("Largura do arquivo = " + CabecalhoArquivo.biWidth + " bytes ou " + (float)CabecalhoArquivo.biWidth / 1024 + " KB.");
            Console.WriteLine("Altura do arquivo  = " + CabecalhoArquivo.biHeight + " bytes ou " + (float)CabecalhoArquivo.biHeight/ 1024 + " KB.");
            Console.WriteLine("Número de planos de imagem = " + CabecalhoArquivo.biPlanes);
            Console.WriteLine("Quantidade de bits por pixel = " + CabecalhoArquivo.biBitCount + " bytes.");
            Console.WriteLine("Compressão usada = " + (CabecalhoArquivo.biCompression));
            Console.WriteLine("Tamanho da Imagem (dados) em byte = " + (CabecalhoArquivo.biSizeImage));
            Console.WriteLine("Resolução horizontal em pixels por metro = " + (CabecalhoArquivo.biXPPMeter));
            Console.WriteLine("Resolução vertical em pixels por metro = " + (CabecalhoArquivo.biYPPMeter));
            Console.WriteLine("Número de cores usadas na imagem = " + (CabecalhoArquivo.biClrUsed));
            Console.WriteLine("Número de cores importantes = " + (CabecalhoArquivo.biClrImpor));

            
            

            

            for (int i = 0; i < infile.Length; ++i) aux += (char)infile.ReadByte();
            char caracter = aux[0];


            for (int i =1078; i< aux.Length; i++)
            {
                if(aux[i] == caracter && contador < 255)
                {
                    contador++;

                }
                else
                {
                    //Console.WriteLine(contador + "-" + caracter);
                    outfile.WriteByte((byte)contador);
                    outfile.WriteByte((byte)caracter);
                    contador = 1;
                    caracter = aux[i];
                }
            }
            //Console.WriteLine(contador + "-" + caracter);
            outfile.WriteByte((byte)contador);
            outfile.WriteByte((byte)caracter);
 
            infile.Close();
            Console.ReadKey();
        }
    }
}
