using Model;
using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Net;
using System.Net.Mail;
using Utils.Interface;

namespace Utils
{

    public static class StaticStore
    {
        private static esevairefModel _lastPostedModel;

        public static void Save(esevairefModel model)
        {
            _lastPostedModel = model;
        }

        public static esevairefModel Fetch()
        {
            return _lastPostedModel;
        }
    }



}
