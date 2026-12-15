using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ED262C

{
    [Serializable]
    public class SimpleArrayList<T> : ISimpleList<T>, IEnumerable<T>
    {
        // Internamente, la lista contiene un array para guardar los datos
        [SerializeField] T[] internalArray;

        // La lista lleva la cuenta de cuantos elementos hay
        [SerializeField] int count = 0;

        // Si no especificamos, arranca el array con 4 elementos
        int defaultCapacity = 4;

        // Propiedad publica que muestra cuantos elementos hay (solo lectura)
        public int Count { get => count; }

        // Indexer: permite usar la lista como si fuera un array
        // Ej: myList[5]
        public T this[int index]
        {
            // Esto se llama cuando hacemos Debug.Log(myList[3])
            // Devuelve lo que este guardado en index
            get => internalArray[index];

            // Esto se llama cuando hacemos myList[3] = 10;
            // El dato al que igualemos se guarda en index
            set => internalArray[index] = value;
        }

        // Constructor: se llama cuando hacemos "new" 
        // Ej: SimpleArrayList myList = new SimpleArrayList()
        // Configura el array con los valores por defecto
        public SimpleArrayList()
        {
            internalArray = new T[defaultCapacity];
        }
        public SimpleArrayList(int initialCapacity)
        {
            internalArray = new T[Mathf.Max(initialCapacity, 1)];
        }
        public SimpleArrayList(T[] array)
        {
            internalArray = array;
            count = array.Length;
        }
        // Add agrega el elemento item al final
        //ARREGLAR
        public void Add(T item)
        {
            // Primero chequeamos que haya espacio
            ValidateSize(count + 1);

            // La cantidad de elementos ocupados es igual al primer indice  libre 
            internalArray[count] = item;
            count++;
        }

        // Remove busca a item en la Lista, y elimina la primera instancia de item
        // Ej: List {2, 3, 3, 8} y Remove(3)
        //          {2, X, 3, 8} -> {2, 3, 8}
        public bool Remove(T item)
        {
            // Recorremos todo el array hasta count
            for (int i = 0; i < count; i++)
            {
                // Si el elemento actual es igual a item, removemos
                if (internalArray[i].Equals(item))
                {
                    ShiftLeft(i, 1);
                    count--;
                    return true;
                }
            }
            return false;
        }
        public void Insert(int index, T item)
        {
            if (index < 0 || index > count)
                throw new ArgumentOutOfRangeException("Index is outside of bounds");

            //Garantizamos que haya un lugar en el array
            ValidateSize(count + 1);

            //Corremos todo lo que venga despues del indice para dejar lugar
            ShiftRight(index);
            //Guardamos el item en el espacio liberado anteriormente
            internalArray[index] = item;
            count++;
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count)
                throw new ArgumentOutOfRangeException("Index is outside of bounds");

            ShiftLeft(index, 1);
            count--;
        }
        public void AddRange(T[] items)
        {
            //Garantizamos que haya espacio
            //Al ultimo indice
            ValidateSize(count + items.Length);

            //El bucle recorre todos los elementos del array items
            for (int i = 0; i < items.Length; i++)
            {
                //Guardamos el elemento de items actual en el espacio vacio
                internalArray[count] = items[i];
                //Corremos el espacio vacio para no guardar siempre en el mismo lugar
                count++;
            }
        }
        public void RemoveRange(int index, int count)
        {
            if (index < 0 || index >= this.count)
                throw new ArgumentOutOfRangeException("Index is outside of bounds");

            if (index + count > this.count)
                throw new ArgumentException("Offset and remove count exceed the last element on the list");

            ShiftLeft(index, count);
            this.count -= count;

        }
        public bool Contains(T item)
        {
            // Recorremos todo el array hasta count
            for (int i = 0; i < count; i++)
            {
                // Si el elemento actual es igual a item, true
                if (internalArray[i].Equals(item)) return true;
            }

            // Si llego hasta aca, no estaba
            return false;
        }

        // Reseteamos el array y el count a 0
        public void Clear()
        {
            count = 0;
            internalArray = new T[defaultCapacity];
        }
        //ARREGLAR
        void ValidateSize(int nextIndex)
        {
            if (nextIndex >= internalArray.Length) Resize(nextIndex);
        }

        void Resize(int targetAmount)
        {
            int currentLength = internalArray.Length;

            while (targetAmount > currentLength)
                currentLength *= 2;

            // Creamos un array del doble de largo que el actual
            T[] nextArray = new T[currentLength];

            // Copiamos todo lo que hay en el array actual al nuevo
            for (int i = 0; i < count; i++)
                nextArray[i] = internalArray[i];

            // Reemplazamos el array actual por el nuevo
            internalArray = nextArray;
        }

        // Corremos todo lo que viene despues de index, uno para adelante
        void ShiftLeft(int index, int offset)
        {
            for (int i = index; i < count - offset; i++)
            {
                // Lo que esta en el casillero actual se pisa con el siguiente
                internalArray[i] = internalArray[i + offset];
            }
            for (int i = count - offset; i < count; i++)
            {
                internalArray[i] = default;
            }
        }
        void ShiftRight(int index)
        {
            //Vamos al reves que shiftLeft
            //Desde despues del ultimo hasta el index
            //i-- porque va de atras para adelante
            for (int i = count; i > index; i--)
            {
                // Lo que esta en el casillero actual se pisa con el anterior
                internalArray[i] = internalArray[i - 1];
            }
            //Vaciamos el espacio donde vamos a insertar (no es necesario)
            internalArray[index] = default;
        }

        public T[] ToArray()
        {
            T[] result = new T[count];

            for (int i = 0; i < count; i++)
                result[i] = internalArray[i];

            return result;
        }
        //Estos 2 siguientes son implementacions de la Interfaz IEnumerable, lo puse para poder usar el foreach con la lista en WEapon
        public IEnumerator<T> GetEnumerator()
        {
            // el tield return devuelve el elemnto correspondiente y queda guardado donde esta, asi la proxima vez que se llame sigue desde ahi
            for (int i = 0; i < count; i++)
            {
                yield return internalArray[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        //Chquea si hay algun elemento que cumpla con las condiciones que se le pasa con el Predicate
        public bool Exists(Predicate<T> match)
        {
            for (int i = 0; i < count; i++)
            {
                if (match(internalArray[i])) return true;
            }
            return false;
        }
        //Aca se usa el Predicate para pasarle una lista de condiciones para saber que elementos eliminar (los que cumplen con las condiciones)
        //Por las dudas les dejo la explicacion de que es un Predicate como puedo, es un tipo de delegado que te devuelve un bool, vos le pasas una funcion o lista de condiciones, y el predicate chequea que el elemento cumpla con las condiciones
        public void RemoveAll(Predicate<T> match)
        {
            int i = 0;
            while (i < count)
            {
                if (match(internalArray[i]))
                {
                    //Aca no se aumenta el indice porque cuando borro un elemento, el siguiente se corre a ese lugar, y como quiero chequearlo, lo dejo ahi
                    ShiftLeft(i, 1);
                    //Pero obviamente si borre un elemento de la lista, tengo que bajar count
                    count--;
                }
                else
                {
                    //Si no encuentro un elemento que cumpla con las condiciones, ahi si aumento el indice para ver el siguiente elemento
                    i++;
                }
            }
        }
    }
}