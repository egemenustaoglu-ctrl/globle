using System;
using System.Collections.Generic;

namespace MarsRomantik.Core.Map
{
    /// <summary>
    /// Geri sarılabilir birleşim ormanı: element grupları (<see cref="ElementGroups"/>) ve hatlar
    /// (<see cref="TrackNetwork"/>) bunu kullanır. Her düğüm bir ağaçtır; birleşimde küçük ağaç büyüğün altına girer, yol
    /// sıkıştırılmaz. Kök düğüm ağacın toplamlarını tutar: büyüklük, açık kenar, düğüm sayısı ve işaret (ör. enerji).
    /// <para>
    /// Her yerleştirme bir çerçeve açar (<see cref="BeginFrame"/>). Çerçeve içindeki her değişiklikten önce eski değer
    /// günlüğe yazılır; <see cref="RollbackFrame"/> son çerçeveyi birebir geri alır ve o çerçevede eklenen düğümleri
    /// atar. Günlük bilerek kırpılmaz: hamle başına birkaç düzine kayıt düşer.
    /// </para>
    /// </summary>
    internal sealed class RollbackForest
    {
        private readonly List<int> _parent = new List<int>();
        private readonly List<int> _size = new List<int>();
        private readonly List<int> _open = new List<int>();
        private readonly List<int> _count = new List<int>();
        private readonly List<int> _mark = new List<int>();
        private readonly List<int> _adaptiveOpen = new List<int>();
        private readonly List<LogEntry> _log = new List<LogEntry>();
        private readonly List<Frame> _frames = new List<Frame>();

        private enum Field : byte
        {
            Parent,
            Size,
            Open,
            Count,
            Mark,
            AdaptiveOpen,
        }

        private readonly struct LogEntry
        {
            public LogEntry(Field field, int node, int old)
            {
                Field = field;
                Node = node;
                Old = old;
            }

            public Field Field { get; }
            public int Node { get; }
            public int Old { get; }
        }

        private readonly struct Frame
        {
            public Frame(int nodeCount, int logCount, int rootCount)
            {
                NodeCount = nodeCount;
                LogCount = logCount;
                RootCount = rootCount;
            }

            public int NodeCount { get; }
            public int LogCount { get; }
            public int RootCount { get; }
        }

        /// <summary>Düğüm sayısı.</summary>
        public int NodeCount => _parent.Count;

        /// <summary>Ağaç (kök) sayısı.</summary>
        public int RootCount { get; private set; }

        /// <summary>Açık çerçeve sayısı.</summary>
        public int FrameCount => _frames.Count;

        /// <summary>Yeni bir yerleştirmenin çerçevesini açar.</summary>
        public void BeginFrame()
        {
            _frames.Add(new Frame(_parent.Count, _log.Count, RootCount));
        }

        /// <summary>Son çerçeveyi geri alır: değişiklikler ters sırayla geri yazılır, çerçevede eklenen düğümler atılır.</summary>
        public void RollbackFrame()
        {
            if (_frames.Count == 0)
            {
                throw new InvalidOperationException("Geri alınacak çerçeve yok.");
            }
            Frame frame = _frames[_frames.Count - 1];
            _frames.RemoveAt(_frames.Count - 1);
            for (int i = _log.Count - 1; i >= frame.LogCount; i--)
            {
                LogEntry entry = _log[i];
                ListOf(entry.Field)[entry.Node] = entry.Old;
            }
            _log.RemoveRange(frame.LogCount, _log.Count - frame.LogCount);
            int removed = _parent.Count - frame.NodeCount;
            _parent.RemoveRange(frame.NodeCount, removed);
            _size.RemoveRange(frame.NodeCount, removed);
            _open.RemoveRange(frame.NodeCount, removed);
            _count.RemoveRange(frame.NodeCount, removed);
            _mark.RemoveRange(frame.NodeCount, removed);
            _adaptiveOpen.RemoveRange(frame.NodeCount, removed);
            RootCount = frame.RootCount;
        }

        /// <summary>
        /// Yeni bir kök düğüm ekler (büyüklüğü verilir, açık kenar 0, düğüm sayısı 1). Çerçevede eklenen düğüm günlüğe
        /// girmez; geri almada tümüyle atılır.
        /// </summary>
        public int Add(int size)
        {
            int node = _parent.Count;
            _parent.Add(node);
            _size.Add(size);
            _open.Add(0);
            _count.Add(1);
            _mark.Add(0);
            _adaptiveOpen.Add(0);
            RootCount++;
            return node;
        }

        /// <summary>Düğümün kökü.</summary>
        public int Find(int node)
        {
            while (_parent[node] != node)
            {
                node = _parent[node];
            }
            return node;
        }

        /// <summary>Düğüm bir kök mü.</summary>
        public bool IsRoot(int node) => _parent[node] == node;

        public int Size(int root) => _size[root];

        public int Open(int root) => _open[root];

        public int Count(int root) => _count[root];

        public int Mark(int root) => _mark[root];

        /// <summary>Ağacın bukalemun karolardaki açık (henüz renk almamış, boş hücreye bakan) kenar sayısı.</summary>
        public int AdaptiveOpen(int root) => _adaptiveOpen[root];

        /// <summary>Kökün bukalemun açık kenar sayısını değiştirir.</summary>
        public void AddAdaptiveOpen(int root, int delta)
        {
            Set(Field.AdaptiveOpen, root, _adaptiveOpen[root] + delta);
        }

        /// <summary>Kökün büyüklüğünü değiştirir (bukalemun karo sonradan kenar kazanınca).</summary>
        public void AddSize(int root, int delta)
        {
            Set(Field.Size, root, _size[root] + delta);
        }

        /// <summary>Kökün açık kenar sayısını değiştirir.</summary>
        public void AddOpen(int root, int delta)
        {
            Set(Field.Open, root, _open[root] + delta);
        }

        /// <summary>Kökün işaretini değiştirir (ör. enerjili karo sayısı).</summary>
        public void AddMark(int root, int delta)
        {
            Set(Field.Mark, root, _mark[root] + delta);
        }

        /// <summary>İki düğümün ağaçlarını birleştirir; zaten aynı ağaçtaysa false. Toplamlar köke eklenir.</summary>
        public bool Union(int a, int b)
        {
            int rootA = Find(a);
            int rootB = Find(b);
            if (rootA == rootB)
            {
                return false;
            }
            if (_size[rootA] < _size[rootB])
            {
                (rootA, rootB) = (rootB, rootA);
            }
            Set(Field.Parent, rootB, rootA);
            Set(Field.Size, rootA, _size[rootA] + _size[rootB]);
            Set(Field.Open, rootA, _open[rootA] + _open[rootB]);
            Set(Field.Count, rootA, _count[rootA] + _count[rootB]);
            Set(Field.Mark, rootA, _mark[rootA] + _mark[rootB]);
            Set(Field.AdaptiveOpen, rootA, _adaptiveOpen[rootA] + _adaptiveOpen[rootB]);
            RootCount--;
            return true;
        }

        private void Set(Field field, int node, int value)
        {
            List<int> list = ListOf(field);
            _log.Add(new LogEntry(field, node, list[node]));
            list[node] = value;
        }

        private List<int> ListOf(Field field)
        {
            switch (field)
            {
                case Field.Parent:
                    return _parent;
                case Field.Size:
                    return _size;
                case Field.Open:
                    return _open;
                case Field.Count:
                    return _count;
                case Field.Mark:
                    return _mark;
                case Field.AdaptiveOpen:
                    return _adaptiveOpen;
                default:
                    throw new InvalidOperationException("Bilinmeyen alan: " + field);
            }
        }
    }
}
