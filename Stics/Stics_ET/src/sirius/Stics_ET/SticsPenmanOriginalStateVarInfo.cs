
using System;
using System.Collections.Generic;
using CRA.ModelLayer.Core;
using System.Reflection;
using CRA.ModelLayer.ParametersManagement;   

namespace SiriusQualitySticsPenmanOriginal.DomainClass
                                {
                                    public class SticsPenmanOriginalStateVarInfo : IVarInfoClass
                                    {

                                        static SticsPenmanOriginalStateVarInfo()
                                        {
                                            SticsPenmanOriginalStateVarInfo.DescribeVariables();
                                        }

                                        public virtual string Description
                                        {
                                            get { return "SticsPenmanOriginalState Domain class of the component";}
                                        }

                                        public string URL
                                        {
                                            get { return "http://" ;}
                                        }

                                        public string DomainClassOfReference
                                        {
                                            get { return "SticsPenmanOriginalState";}
                                        }

                                        static void DescribeVariables()
                                        {
                                        }

                                    }
                                }