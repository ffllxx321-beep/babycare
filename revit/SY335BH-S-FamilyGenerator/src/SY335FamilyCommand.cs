using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace SY335BH_S_FamilyGenerator
{
    [Transaction(TransactionMode.Manual)]
    public class SY335FamilyCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            Application app = uiapp.Application;

            string templatePath = app.FamilyTemplatePath + "\\English_I\\Metric Generic Model.rft";
            Document familyDoc;
            try
            {
                familyDoc = app.NewFamilyDocument(templatePath);
            }
            catch (Exception ex)
            {
                message = "Unable to open Generic Model family template: " + ex.Message;
                return Result.Failed;
            }

            using (Transaction tx = new Transaction(familyDoc, "Build SY335BH-S Parametric Family Skeleton"))
            {
                tx.Start();

                FamilyManager fm = familyDoc.FamilyManager;
                AddInstanceAngleParameter(fm, "SY_UpperSwingAngle", 0);
                AddInstanceAngleParameter(fm, "SY_BoomAngle", 32);
                AddInstanceAngleParameter(fm, "SY_StickAngle", -62);
                AddInstanceAngleParameter(fm, "SY_BucketAngle", -68);
                AddInstanceYesNoParameter(fm, "SY_ShowHydraulicCylinders", 1);
                AddInstanceYesNoParameter(fm, "SY_ShowSANYDecals", 1);

                AddTypeLengthParameter(fm, "SY_TransportLength", 10700);
                AddTypeLengthParameter(fm, "SY_TransportWidth", 3190);
                AddTypeLengthParameter(fm, "SY_TransportHeight", 3470);
                AddTypeLengthParameter(fm, "SY_BoomLength", 6150);
                AddTypeLengthParameter(fm, "SY_StickLength", 2900);
                AddTypeLengthParameter(fm, "SY_TrackGauge", 2590);
                AddTypeLengthParameter(fm, "SY_TrackLength", 5066);
                AddTypeLengthParameter(fm, "SY_TrackGroundLength", 3916);

                AddMaterialParameter(fm, "MAT_BodyYellow");
                AddMaterialParameter(fm, "MAT_TrackBlack");
                AddMaterialParameter(fm, "MAT_BucketDark");
                AddMaterialParameter(fm, "MAT_Glass");
                AddMaterialParameter(fm, "MAT_HydraulicChrome");
                AddMaterialParameter(fm, "MAT_HoseRubber");
                AddMaterialParameter(fm, "MAT_DecalRedWhiteBlack");

                BuildSkeletonReferencePlanes(familyDoc);

                tx.Commit();
            }

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string outputPath = System.IO.Path.Combine(desktopPath, "SY335BH-S_Excavator_Parametric.rfa");
            SaveAsOptions saveOptions = new SaveAsOptions { OverwriteExistingFile = true };
            familyDoc.SaveAs(outputPath, saveOptions);
            familyDoc.Close(false);

            TaskDialog.Show("SY335BH-S", "Family skeleton created at:\n" + outputPath + "\n\nNext step: run nested family builder commands to populate TrackAssembly, UpperAssembly, Cab, Boom, Stick, Bucket and Hydraulic components.");
            return Result.Succeeded;
        }

        private static void AddInstanceAngleParameter(FamilyManager fm, string name, double defaultDegrees)
        {
            FamilyParameter p = fm.AddParameter(name, GroupTypeId.Geometry, SpecTypeId.Angle, true);
            double radians = defaultDegrees * Math.PI / 180.0;
            fm.Set(p, radians);
        }

        private static void AddInstanceYesNoParameter(FamilyManager fm, string name, int defaultValue)
        {
            FamilyParameter p = fm.AddParameter(name, GroupTypeId.Visibility, SpecTypeId.Boolean.YesNo, true);
            fm.Set(p, defaultValue);
        }

        private static void AddTypeLengthParameter(FamilyManager fm, string name, double mm)
        {
            FamilyParameter p = fm.AddParameter(name, GroupTypeId.Dimensions, SpecTypeId.Length, false);
            double feet = UnitUtils.ConvertToInternalUnits(mm, UnitTypeId.Millimeters);
            fm.Set(p, feet);
        }

        private static void AddMaterialParameter(FamilyManager fm, string name)
        {
            fm.AddParameter(name, GroupTypeId.Materials, SpecTypeId.Reference.Material, false);
        }

        private static void BuildSkeletonReferencePlanes(Document doc)
        {
            View view = doc.ActiveView;
            SketchPlane sp = SketchPlane.Create(doc, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, XYZ.Zero));

            Line centerline = Line.CreateBound(new XYZ(-50, 0, 0), new XYZ(50, 0, 0));
            doc.FamilyCreate.NewModelCurve(centerline, sp);

            List<double> keyStationsMm = new List<double> { -2533, 0, 3075, 6150, 9050, 10700 };
            foreach (double station in keyStationsMm)
            {
                double x = UnitUtils.ConvertToInternalUnits(station, UnitTypeId.Millimeters);
                Line marker = Line.CreateBound(new XYZ(x, -5, 0), new XYZ(x, 5, 0));
                doc.FamilyCreate.NewModelCurve(marker, sp);
            }
        }
    }
}
