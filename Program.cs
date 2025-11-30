using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using System.Runtime.InteropServices;
using System.IO.IsolatedStorage;

namespace MAT102_Assessment3_Banki_Balazs_Quaternion
{
    internal class Program
    {
        static void Main(string[] args)
        {


            // q = w + xi + yj + zk
            // w - rotation amount  w=1
            // x, y, z - the axis to rotate around
            // i, j, k - 3D directions    
            int[] QuaternionA = new int[4] { 1, 2, 3, 4 }; // w z y x
            int[] QuaternionB = new int[4] { 2, 3, 4, 5 };
            int[,] Matrix;
            int[,] MatrixA = ConvertingQuaterniontoMatrix(QuaternionA);
            int[,] MatrixB = ConvertingQuaterniontoMatrix(QuaternionB);
            Console.WriteLine("Quaternion A converted into Matrix A :");
            PrintMatrix(MatrixA);
            Console.WriteLine("Quaternion B converted into Matrix B :");
            PrintMatrix(MatrixB);
            int[] MultipliedQuaternion = Multiplying(QuaternionA, QuaternionB);
            Console.WriteLine("Multiplied Quaternion A and B :");
            PrintQuaternion(MultipliedQuaternion);
            int[] NormalizedQuaternion = Normalizing(MultipliedQuaternion);
            Console.WriteLine("Normalized Multiplied Quaternion :");
            PrintQuaternion(NormalizedQuaternion);
            int[] ConjugatedQuaternion = Conjugating(NormalizedQuaternion);
            Console.WriteLine("Conjugated Normalized Multiplied Quaternion :");
            PrintQuaternion(ConjugatedQuaternion);
            Console.ReadLine();

            int[,] ConvertingQuaterniontoMatrix(int[] quaternion)
            {
                int[,] matrix = new int[4, 4]                                       // encoding quaternions as 4x4 matrices
                {
                    { quaternion[0], -quaternion[3], quaternion[2], quaternion[1] }, // w -z y x
                    { quaternion[3], quaternion[0], -quaternion[1], quaternion[2] }, // z w -x y
                    { -quaternion[2], quaternion[1], quaternion[0], quaternion[3] }, // -y x w z
                    { -quaternion[1], -quaternion[2], -quaternion[3], quaternion[0] } // -x -y -z w
                };
                return matrix;
            }
            int[] Multiplying(int[] quaternionA, int[] quaternionB)
                {
                    int[] result = new int[4];
                    result[0] = (quaternionA[0] * quaternionB[0]) - (quaternionA[1] * quaternionB[1]) - (quaternionA[2] * quaternionB[2]) - (quaternionA[3] * quaternionB[3]);
                    result[1] = (quaternionA[0] * quaternionB[1]) + (quaternionA[1] * quaternionB[0]) + (quaternionA[2] * quaternionB[3]) - (quaternionA[3] * quaternionB[2]);
                    result[2] = (quaternionA[0] * quaternionB[2]) - (quaternionA[1] * quaternionB[3]) + (quaternionA[2] * quaternionB[0]) + (quaternionA[3] * quaternionB[1]);
                    result[3] = (quaternionA[0] * quaternionB[3]) + (quaternionA[1] * quaternionB[2]) - (quaternionA[2] * quaternionB[1]) + (quaternionA[3] * quaternionB[0]);
                    return result;
                }
            int[] Normalizing(int[] quaternion)
            {
                double norm = Math.Sqrt(
                    quaternion[0] * quaternion[0] +
                    quaternion[1] * quaternion[1] +
                    quaternion[2] * quaternion[2] +
                    quaternion[3] * quaternion[3]
                );
                for (int i = 0; i < 4; i++)
                {
                    quaternion[i] = (int)(quaternion[i] / norm);
                }
                return quaternion;
            }
            int[] Conjugating( int [] quaternion)
            {
                int[] conjugatedQuaternion = new int[4];
                conjugatedQuaternion[0] = quaternion[0];
                conjugatedQuaternion[1] = -quaternion[1];
                conjugatedQuaternion[2] = -quaternion[2];
                conjugatedQuaternion[3] = -quaternion[3];
                return conjugatedQuaternion;
            }
            void PrintQuaternion(int[] quaternion)
            {
                Console.WriteLine($"Quaternion: {quaternion[0]} + {quaternion[1]}i + {quaternion[2]}j + {quaternion[3]}k");
            }
            int PrintMatrix(int[,] matrix)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        Console.Write(matrix[i, j] + " ");
                    }
                    Console.WriteLine();
                }
                return 0;
            }


        }
    }

    
}

