namespace MetodosDeOrdenamiento
{
    internal class Order
    {
        public static long Comparaciones;


        public static void ResetContador()
        {
            Comparaciones = 0;
        }


        // -------- BURBUJA --------
        public static void BubbleSort(int[] arr)
        {
            ResetContador();
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    Comparaciones++;
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }


        // -------- INSERCIÓN --------
        public static void InsertionSort(int[] arr)
        {
            ResetContador();
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;


                while (j >= 0)
                {
                    Comparaciones++;
                    if (arr[j] > key)
                    {
                        arr[j + 1] = arr[j];
                        j--;
                    }
                    else break;
                }
                arr[j + 1] = key;
            }
        }


        // -------- SELECCIÓN --------
        public static void SelectionSort(int[] arr)
        {
            ResetContador();
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    Comparaciones++;
                    if (arr[j] < arr[min])
                        min = j;
                }
                int temp = arr[min];
                arr[min] = arr[i];
                arr[i] = temp;
            }
        }
        // -------- QUICKSORT --------
        public static void QuickSort(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSort(arr, low, pi - 1);
                QuickSort(arr, pi + 1, high);
            }
        }
        private static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;


            for (int j = low; j < high; j++)
            {
                Comparaciones++;
                if (arr[j] < pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
            int temp2 = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = temp2;
            return i + 1;
        }
    }
}