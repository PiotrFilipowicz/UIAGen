//------------------------------------------------------------------------------
// <copyright file="Wrapper.WrapperOverrides.cs" company="Piotr Filipowicz">
//     Copyright (c) 2026 Piotr Filipowicz.
//     SPDX-License-Identifier: LGPL-3.0-or-later WITH GCC-exception-3.1
//     Licensed under GNU LGPL v3 with Code Generation Exception.
// </copyright>
// <security>
//     Integrity Notice: Official commits, tags, and release artifacts of this
//     project are cryptographically signed.
// </security>
//------------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using static TlbResolver;

namespace UiaAdapter;

public partial class UiaAdapterWrapper {
    private static readonly Dictionary<string, Dictionary<string, ObjectMethodTransform>> ObjectTransformsByApp = new(StringComparer.OrdinalIgnoreCase) {
        ["AutoCAD"] = new(StringComparer.OrdinalIgnoreCase) {
            // --- IAcadEntity / Transformacje / Geometria ---
            ["ArrayPolar"] = new(ObjectParamKind.ObjectArray, ("CenterPoint", ObjectParamKind.DoubleArray)),
            ["Move"] = new(("FromPoint", ObjectParamKind.DoubleArray), ("ToPoint", ObjectParamKind.DoubleArray)),
            ["Rotate"] = new(("BasePoint", ObjectParamKind.DoubleArray)),
            ["Rotate3D"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray)),
            ["Mirror"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray)),
            ["Mirror3D"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray), ("point3", ObjectParamKind.DoubleArray)),
            ["ScaleEntity"] = new(("BasePoint", ObjectParamKind.DoubleArray)),
            ["TransformBy"] = new(("TransformationMatrix", ObjectParamKind.DoubleMatrix)),
            ["GetBoundingBox"] = new(("MinPoint", ObjectParamKind.DoubleArray), ("MaxPoint", ObjectParamKind.DoubleArray)),
            ["IntersectWith"] = new(ObjectParamKind.DoubleArray),

            // --- XData / XRecord ---
            ["GetXData"] = new(("XDataType", ObjectParamKind.ShortArray), ("XDataValue", ObjectParamKind.ObjectArray)),
            ["SetXData"] = new(("XDataType", ObjectParamKind.ShortArray), ("XDataValue", ObjectParamKind.ObjectArray)),
            ["GetXRecordData"] = new(("XRecordDataType", ObjectParamKind.ShortArray), ("XRecordDataValue", ObjectParamKind.ObjectArray)),
            ["SetXRecordData"] = new(("XRecordDataType", ObjectParamKind.ShortArray), ("XRecordDataValue", ObjectParamKind.ObjectArray)),

            // --- Tworzenie obiektów (ModelSpace / PaperSpace / Block) ---
            ["Add3DFace"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray), ("point3", ObjectParamKind.DoubleArray), ("Point4", ObjectParamKind.DoubleArray)),
            ["Add3DMesh"] = new(("PointsMatrix", ObjectParamKind.DoubleArray)),
            ["Add3DPoly"] = new(("PointsArray", ObjectParamKind.DoubleArray)),
            ["AddArc"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddAttribute"] = new(("InsertionPoint", ObjectParamKind.DoubleArray)),
            ["AddBox"] = new(("Origin", ObjectParamKind.DoubleArray)),
            ["AddCircle"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddCone"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddCylinder"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddDimAligned"] = new(("ExtLine1Point", ObjectParamKind.DoubleArray), ("ExtLine2Point", ObjectParamKind.DoubleArray), ("TextPosition", ObjectParamKind.DoubleArray)),
            ["AddDimAngular"] = new(("AngleVertex", ObjectParamKind.DoubleArray), ("FirstEndPoint", ObjectParamKind.DoubleArray), ("SecondEndPoint", ObjectParamKind.DoubleArray), ("TextPoint", ObjectParamKind.DoubleArray)),
            ["AddDimDiametric"] = new(("ChordPoint", ObjectParamKind.DoubleArray), ("FarChordPoint", ObjectParamKind.DoubleArray)),
            ["AddDimRotated"] = new(("ExtLine1Point", ObjectParamKind.DoubleArray), ("ExtLine2Point", ObjectParamKind.DoubleArray), ("DimLineLocation", ObjectParamKind.DoubleArray)),
            ["AddDimOrdinate"] = new(("DefinitionPoint", ObjectParamKind.DoubleArray), ("LeaderEndPoint", ObjectParamKind.DoubleArray)),
            ["AddDimRadial"] = new(("Center", ObjectParamKind.DoubleArray), ("ChordPoint", ObjectParamKind.DoubleArray)),
            ["AddDim3PointAngular"] = new(("AngleVertex", ObjectParamKind.DoubleArray), ("FirstEndPoint", ObjectParamKind.DoubleArray), ("SecondEndPoint", ObjectParamKind.DoubleArray), ("TextPoint", ObjectParamKind.DoubleArray)),
            ["AddDimArc"] = new(("ArcCenter", ObjectParamKind.DoubleArray), ("FirstEndPoint", ObjectParamKind.DoubleArray), ("SecondEndPoint", ObjectParamKind.DoubleArray), ("ArcPoint", ObjectParamKind.DoubleArray)),
            ["AddDimRadialLarge"] = new(("Center", ObjectParamKind.DoubleArray), ("ChordPoint", ObjectParamKind.DoubleArray), ("OverrideCenter", ObjectParamKind.DoubleArray), ("JogPoint", ObjectParamKind.DoubleArray)),
            ["AddEllipse"] = new(("Center", ObjectParamKind.DoubleArray), ("MajorAxis", ObjectParamKind.DoubleArray)),
            ["AddEllipticalCone"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddEllipticalCylinder"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddLeader"] = new(("PointsArray", ObjectParamKind.DoubleArray)),
            ["AddMText"] = new(("InsertionPoint", ObjectParamKind.DoubleArray)),
            ["AddPoint"] = new(("Point", ObjectParamKind.DoubleArray)),
            ["AddLightWeightPolyline"] = new(("VerticesList", ObjectParamKind.DoubleArray)),
            ["AddPolyline"] = new(("VerticesList", ObjectParamKind.DoubleArray)),
            ["AddRay"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray)),
            ["AddRegion"] = new(ObjectParamKind.ObjectArray, ("ObjectList", ObjectParamKind.ObjectArray)),
            ["AddRevolvedSolid"] = new(("AxisPoint", ObjectParamKind.DoubleArray), ("AxisDir", ObjectParamKind.DoubleArray)),
            ["AddShape"] = new(("InsertionPoint", ObjectParamKind.DoubleArray)),
            ["AddSolid"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray), ("point3", ObjectParamKind.DoubleArray), ("Point4", ObjectParamKind.DoubleArray)),
            ["AddSphere"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddSpline"] = new(("PointsArray", ObjectParamKind.DoubleArray), ("StartTangent", ObjectParamKind.DoubleArray), ("EndTangent", ObjectParamKind.DoubleArray)),
            ["AddText"] = new(("InsertionPoint", ObjectParamKind.DoubleArray)),
            ["AddTolerance"] = new(("InsertionPoint", ObjectParamKind.DoubleArray), ("Direction", ObjectParamKind.DoubleArray)),
            ["AddTorus"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddTrace"] = new(("PointsArray", ObjectParamKind.DoubleArray)),
            ["AddWedge"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["AddXline"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray)),
            ["InsertBlock"] = new(("InsertionPoint", ObjectParamKind.DoubleArray), ("Password", ObjectParamKind.OptionalString)),
            ["AddHatch"] = new(("HatchObjectType", ObjectParamKind.OptionalInt)),
            ["AddRaster"] = new(("InsertionPoint", ObjectParamKind.DoubleArray)),
            ["AddLine"] = new(("StartPoint", ObjectParamKind.DoubleArray), ("EndPoint", ObjectParamKind.DoubleArray)),
            ["AddMInsertBlock"] = new(("InsertionPoint", ObjectParamKind.DoubleArray), ("Password", ObjectParamKind.OptionalString)),
            ["AddPolyfaceMesh"] = new(("VertexList", ObjectParamKind.DoubleArray), ("FaceList", ObjectParamKind.ShortArray)),
            ["AddMLine"] = new(("VertexList", ObjectParamKind.DoubleArray)),
            ["AttachExternalReference"] = new(("InsertionPoint", ObjectParamKind.DoubleArray), ("Password", ObjectParamKind.OptionalString)),
            ["AddTable"] = new(("InsertionPoint", ObjectParamKind.DoubleArray)),
            ["AddSection"] = new(("FromPoint", ObjectParamKind.DoubleArray), ("ToPoint", ObjectParamKind.DoubleArray), ("planeVector", ObjectParamKind.DoubleArray)),
            ["AddMLeader"] = new(("PointsArray", ObjectParamKind.DoubleArray)),
            ["AddPViewport"] = new(("Center", ObjectParamKind.DoubleArray)),

            // --- Polyline / Spline / Solid / Hatch / Raster ---
            ["AppendVertex"] = new(("vertex", ObjectParamKind.DoubleArray)),
            ["AddVertex"] = new(("vertex", ObjectParamKind.DoubleArray), ("val", ObjectParamKind.DoubleArray)),
            ["SectionSolid"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray), ("point3", ObjectParamKind.DoubleArray)),
            ["SliceSolid"] = new(("Point1", ObjectParamKind.DoubleArray), ("Point2", ObjectParamKind.DoubleArray), ("point3", ObjectParamKind.DoubleArray)),
            ["SetControlPoint"] = new(("controlPoint", ObjectParamKind.DoubleArray)),
            ["SetFitPoint"] = new(("fitPoint", ObjectParamKind.DoubleArray)),
            ["AddFitPoint"] = new(("fitPoint", ObjectParamKind.DoubleArray)),
            ["AppendOuterLoop"] = new(("ObjectArray", ObjectParamKind.ObjectArray)),
            ["AppendInnerLoop"] = new(("ObjectArray", ObjectParamKind.ObjectArray)),
            ["InsertLoopAt"] = new(("ObjectArray", ObjectParamKind.ObjectArray)),
            ["GetLoopAt"] = new(("ObjectArray", ObjectParamKind.ObjectArray)),
            ["ClipBoundary"] = new(("boundry", ObjectParamKind.DoubleArray)),

            // --- Table / Section / MLeader / DrawOrder ---
            ["HitTest"] = new(
                ("wpt", ObjectParamKind.DoubleArray),
                ("wviewVec", ObjectParamKind.DoubleArray),
                ("varPtHit", ObjectParamKind.DoubleArray),
                ("pPtOnSegment", ObjectParamKind.DoubleArray)),
            ["SelectSubRegion"] = new(
                ("wpt1", ObjectParamKind.DoubleArray),
                ("wpt2", ObjectParamKind.DoubleArray),
                ("wvwVec", ObjectParamKind.DoubleArray),
                ("wvwxVec", ObjectParamKind.DoubleArray)),
            ["CreateJog"] = new(("varPt", ObjectParamKind.DoubleArray)),
            ["GenerateSectionGeometry"] = new(
                ("pIntersectionBoundaryObjs", ObjectParamKind.ObjectArray),
                ("pIntersectionFillObjs", ObjectParamKind.ObjectArray),
                ("pBackgroudnObjs", ObjectParamKind.ObjectArray),
                ("pForegroudObjs", ObjectParamKind.ObjectArray),
                ("pCurveTangencyObjs", ObjectParamKind.ObjectArray)),
            ["AddLeaderLine"] = new(("pointArray", ObjectParamKind.DoubleArray)),
            ["AddLeaderLineEx"] = new(("pointArray", ObjectParamKind.DoubleArray)),
            ["SetLeaderLineVertices"] = new(("pointArray", ObjectParamKind.DoubleArray)),
            ["SetDoglegDirection"] = new(("dirVec", ObjectParamKind.DoubleArray)),
            ["MoveToBottom"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["MoveToTop"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["MoveBelow"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["MoveAbove"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["GetFullDrawOrder"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["GetRelativeDrawOrder"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["SetRelativeDrawOrder"] = new(("Objects", ObjectParamKind.ObjectArray)),

            // --- SelectionSet / Groups / Collections ---
            ["Select"] = new(
                ("Point1", ObjectParamKind.DoubleArray),
                ("Point2", ObjectParamKind.DoubleArray),
                ("FilterType", ObjectParamKind.ShortArray),
                ("FilterData", ObjectParamKind.ObjectArray),
                ("wpt", ObjectParamKind.DoubleArray),
                ("wvwVec", ObjectParamKind.DoubleArray),
                ("wvwxVec", ObjectParamKind.DoubleArray)),
            ["SelectAtPoint"] = new(("Point", ObjectParamKind.DoubleArray), ("FilterType", ObjectParamKind.ShortArray), ("FilterData", ObjectParamKind.ObjectArray)),
            ["SelectByPolygon"] = new(("PointsList", ObjectParamKind.DoubleArray), ("FilterType", ObjectParamKind.ShortArray), ("FilterData", ObjectParamKind.ObjectArray)),
            ["SelectOnScreen"] = new(("FilterType", ObjectParamKind.ShortArray), ("FilterData", ObjectParamKind.ObjectArray)),
            ["AddItems"] = new(("pSelSet", ObjectParamKind.ObjectArray)),
            ["AppendItems"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["RemoveItems"] = new(("Objects", ObjectParamKind.ObjectArray)),

            // --- Utility / Dokument / Plot / Menu / Aplikacja ---
            ["TranslateCoordinates"] = new(ObjectParamKind.DoubleArray, ("Point", ObjectParamKind.DoubleArray), ("OCSNormal", ObjectParamKind.DoubleArray)),
            ["InitializeUserInput"] = new(("KeyWordList", ObjectParamKind.OptionalString)),
            ["GetInteger"] = new(("Prompt", ObjectParamKind.OptionalString)),
            ["GetReal"] = new(("Prompt", ObjectParamKind.OptionalString)),
            ["GetKeyword"] = new(("Prompt", ObjectParamKind.OptionalString)),
            ["GetString"] = new(("Prompt", ObjectParamKind.OptionalString)),
            ["GetAngle"] = new(("Point", ObjectParamKind.DoubleArray), ("Prompt", ObjectParamKind.OptionalString)),
            ["AngleFromXAxis"] = new(("StartPoint", ObjectParamKind.DoubleArray), ("EndPoint", ObjectParamKind.DoubleArray)),
            ["GetCorner"] = new(ObjectParamKind.DoubleArray, ("Point", ObjectParamKind.DoubleArray), ("Prompt", ObjectParamKind.OptionalString)),
            ["GetDistance"] = new(("Point", ObjectParamKind.DoubleArray), ("Prompt", ObjectParamKind.OptionalString)),
            ["GetOrientation"] = new(("Point", ObjectParamKind.DoubleArray), ("Prompt", ObjectParamKind.OptionalString)),
            ["GetPoint"] = new(ObjectParamKind.DoubleArray, ("Point", ObjectParamKind.DoubleArray), ("Prompt", ObjectParamKind.OptionalString)),
            ["PolarPoint"] = new(ObjectParamKind.DoubleArray, ("Point", ObjectParamKind.DoubleArray)),
            ["GetEntity"] = new(("PickedPoint", ObjectParamKind.DoubleArray), ("Prompt", ObjectParamKind.OptionalString)),
            ["GetSubEntity"] = new(("PickedPoint", ObjectParamKind.DoubleArray), ("transMatrix", ObjectParamKind.DoubleMatrix), ("ContextData", ObjectParamKind.IntArray), ("Prompt", ObjectParamKind.OptionalString)),
            ["GetPaperMargins"] = new(("LowerLeft", ObjectParamKind.DoubleArray), ("UpperRight", ObjectParamKind.DoubleArray)),
            ["GetWindowToPlot"] = new(("LowerLeft", ObjectParamKind.DoubleArray), ("UpperRight", ObjectParamKind.DoubleArray)),
            ["SetWindowToPlot"] = new(("LowerLeft", ObjectParamKind.DoubleArray), ("UpperRight", ObjectParamKind.DoubleArray)),
            ["SetLayoutsToPlot"] = new(("layoutList", ObjectParamKind.StringArray)),
            ["PlotToFile"] = new(("plotConfig", ObjectParamKind.OptionalString)),
            ["PlotToDevice"] = new(("plotConfig", ObjectParamKind.OptionalString)),
            ["GetAllProfileNames"] = new(("pNames", ObjectParamKind.StringArray)),
            ["Load"] = new(("BaseMenu", ObjectParamKind.OptionalBool)),
            ["Open"] = new(("ReadOnly", ObjectParamKind.OptionalBool), ("Password", ObjectParamKind.OptionalString)),
            ["Import"] = new(("InsertionPoint", ObjectParamKind.DoubleArray)),
            ["SaveAs"] = new(("SaveAsType", ObjectParamKind.OptionalInt)),
            ["Close"] = new(("SaveChanges", ObjectParamKind.OptionalBool), ("FileName", ObjectParamKind.OptionalString)),
            ["DxfIn"] = new(("LogFileName", ObjectParamKind.OptionalString)),
            ["DxfOut"] = new(("precision", ObjectParamKind.OptionalInt), ("SaveThumbnailImage", ObjectParamKind.OptionalBool)),
            ["ZoomCenter"] = new(("Center", ObjectParamKind.DoubleArray)),
            ["ZoomWindow"] = new(("LowerLeft", ObjectParamKind.DoubleArray), ("UpperRight", ObjectParamKind.DoubleArray)),
            ["CopyObjects"] = new(ObjectParamKind.ObjectArray, ("Objects", ObjectParamKind.ObjectArray), ("IdPairs", ObjectParamKind.ObjectArray)),
            ["BeginRightClick"] = new(("PickPoint", ObjectParamKind.DoubleArray)),
            ["BeginDoubleClick"] = new(("PickPoint", ObjectParamKind.DoubleArray)),
            ["Add"] = new(
                ("Description", ObjectParamKind.OptionalString),
                ("NamedLocation", ObjectParamKind.OptionalString),
                ("InsertionPoint", ObjectParamKind.DoubleArray),
                ("Origin", ObjectParamKind.DoubleArray),
                ("XAxisPoint", ObjectParamKind.DoubleArray),
                ("YAxisPoint", ObjectParamKind.DoubleArray),
                ("ModelType", ObjectParamKind.OptionalBool),
                ("TemplateName", ObjectParamKind.OptionalString))
        },

        ["Office"] = new(StringComparer.OrdinalIgnoreCase) {
            // --- Wspólne dla rysowania wektorowego (Word / Excel / PowerPoint / Office) ---
            ["AddCurve"] = new(("SafeArrayOfPoints", ObjectParamKind.FloatMatrix)),
            ["AddPolyline"] = new(("SafeArrayOfPoints", ObjectParamKind.FloatMatrix)),

            // ================= WORD =================
            ["Word.Quit"] = new ObjectMethodTransform(("RouteDocument", ObjectParamKind.OptionalBool))
                .WithEnums(("SaveChanges", "WdSaveOptions"), ("OriginalFormat", "WdOriginalFormat")),
            ["Word.Close"] = new ObjectMethodTransform(("RouteDocument", ObjectParamKind.OptionalBool))
                .WithEnums(("SaveChanges", "WdSaveOptions"), ("OriginalFormat", "WdOriginalFormat")),
            ["Word.Documents.Add"] = new ObjectMethodTransform(("Template", ObjectParamKind.OptionalString), ("NewTemplate", ObjectParamKind.OptionalBool), ("Visible", ObjectParamKind.OptionalBool))
                .WithEnums(("DocumentType", "WdNewDocumentType")),
            ["Word.AddOld"] = new(("Template", ObjectParamKind.OptionalString), ("NewTemplate", ObjectParamKind.OptionalBool)),
            ["Word.Open"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("ConfirmConversions", ObjectParamKind.OptionalBool),
                ("ReadOnly", ObjectParamKind.OptionalBool),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("PasswordDocument", ObjectParamKind.OptionalString),
                ("PasswordTemplate", ObjectParamKind.OptionalString),
                ("Revert", ObjectParamKind.OptionalBool),
                ("WritePasswordDocument", ObjectParamKind.OptionalString),
                ("WritePasswordTemplate", ObjectParamKind.OptionalString),
                ("Encoding", ObjectParamKind.OptionalInt),
                ("Visible", ObjectParamKind.OptionalBool),
                ("OpenAndRepair", ObjectParamKind.OptionalBool),
                ("NoEncodingDialog", ObjectParamKind.OptionalBool))
                .WithEnums(("Format", "WdOpenFormat"), ("DocumentDirection", "WdDocumentDirection")),
            ["Word.Open2002"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("ConfirmConversions", ObjectParamKind.OptionalBool),
                ("ReadOnly", ObjectParamKind.OptionalBool),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("PasswordDocument", ObjectParamKind.OptionalString),
                ("PasswordTemplate", ObjectParamKind.OptionalString),
                ("Revert", ObjectParamKind.OptionalBool),
                ("WritePasswordDocument", ObjectParamKind.OptionalString),
                ("WritePasswordTemplate", ObjectParamKind.OptionalString),
                ("Encoding", ObjectParamKind.OptionalInt),
                ("Visible", ObjectParamKind.OptionalBool),
                ("OpenAndRepair", ObjectParamKind.OptionalBool),
                ("NoEncodingDialog", ObjectParamKind.OptionalBool))
                .WithEnums(("Format", "WdOpenFormat"), ("DocumentDirection", "WdDocumentDirection")),
            ["Word.Open2000"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("ConfirmConversions", ObjectParamKind.OptionalBool),
                ("ReadOnly", ObjectParamKind.OptionalBool),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("PasswordDocument", ObjectParamKind.OptionalString),
                ("PasswordTemplate", ObjectParamKind.OptionalString),
                ("Revert", ObjectParamKind.OptionalBool),
                ("WritePasswordDocument", ObjectParamKind.OptionalString),
                ("WritePasswordTemplate", ObjectParamKind.OptionalString),
                ("Encoding", ObjectParamKind.OptionalInt),
                ("Visible", ObjectParamKind.OptionalBool))
                .WithEnums(("Format", "WdOpenFormat")),
            ["Word.OpenOld"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("ConfirmConversions", ObjectParamKind.OptionalBool),
                ("ReadOnly", ObjectParamKind.OptionalBool),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("PasswordDocument", ObjectParamKind.OptionalString),
                ("PasswordTemplate", ObjectParamKind.OptionalString),
                ("Revert", ObjectParamKind.OptionalBool),
                ("WritePasswordDocument", ObjectParamKind.OptionalString),
                ("WritePasswordTemplate", ObjectParamKind.OptionalString))
                .WithEnums(("Format", "WdOpenFormat")),
            ["Word.SaveAs2"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("LockComments", ObjectParamKind.OptionalBool),
                ("Password", ObjectParamKind.OptionalString),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("WritePassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("EmbedTrueTypeFonts", ObjectParamKind.OptionalBool),
                ("SaveNativePictureFormat", ObjectParamKind.OptionalBool),
                ("SaveFormsData", ObjectParamKind.OptionalBool),
                ("SaveAsAOCELetter", ObjectParamKind.OptionalBool),
                ("Encoding", ObjectParamKind.OptionalInt),
                ("InsertLineBreaks", ObjectParamKind.OptionalBool),
                ("AllowSubstitutions", ObjectParamKind.OptionalBool),
                ("AddBiDiMarks", ObjectParamKind.OptionalBool))
                .WithEnums(("FileFormat", "WdSaveFormat"), ("LineEnding", "WdLineEndingType"), ("CompatibilityMode", "WdCompatibilityMode")),
            ["Word.SaveAs"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("LockComments", ObjectParamKind.OptionalBool),
                ("Password", ObjectParamKind.OptionalString),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("WritePassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("EmbedTrueTypeFonts", ObjectParamKind.OptionalBool),
                ("SaveNativePictureFormat", ObjectParamKind.OptionalBool),
                ("SaveFormsData", ObjectParamKind.OptionalBool),
                ("SaveAsAOCELetter", ObjectParamKind.OptionalBool),
                ("Encoding", ObjectParamKind.OptionalInt),
                ("InsertLineBreaks", ObjectParamKind.OptionalBool),
                ("AllowSubstitutions", ObjectParamKind.OptionalBool),
                ("AddBiDiMarks", ObjectParamKind.OptionalBool))
                .WithEnums(("FileFormat", "WdSaveFormat"), ("LineEnding", "WdLineEndingType")),
            ["Word.SaveCopyAs"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("LockComments", ObjectParamKind.OptionalBool),
                ("Password", ObjectParamKind.OptionalString),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("WritePassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("EmbedTrueTypeFonts", ObjectParamKind.OptionalBool),
                ("SaveNativePictureFormat", ObjectParamKind.OptionalBool),
                ("SaveFormsData", ObjectParamKind.OptionalBool),
                ("SaveAsAOCELetter", ObjectParamKind.OptionalBool),
                ("Encoding", ObjectParamKind.OptionalInt),
                ("InsertLineBreaks", ObjectParamKind.OptionalBool),
                ("AllowSubstitutions", ObjectParamKind.OptionalBool),
                ("AddBiDiMarks", ObjectParamKind.OptionalBool))
                .WithEnums(("FileFormat", "WdSaveFormat"), ("LineEnding", "WdLineEndingType"), ("CompatibilityMode", "WdCompatibilityMode")),
            ["Word.Document.Range"] = new(("Start", ObjectParamKind.OptionalInt), ("End", ObjectParamKind.OptionalInt)),
            ["Word.PrintOut"] = new ObjectMethodTransform(
                ("Background", ObjectParamKind.OptionalBool),
                ("Append", ObjectParamKind.OptionalBool),
                ("OutputFileName", ObjectParamKind.OptionalString),
                ("From", ObjectParamKind.OptionalString),
                ("To", ObjectParamKind.OptionalString),
                ("Copies", ObjectParamKind.OptionalInt),
                ("Pages", ObjectParamKind.OptionalString),
                ("PrintToFile", ObjectParamKind.OptionalBool),
                ("Collate", ObjectParamKind.OptionalBool),
                ("FileName", ObjectParamKind.OptionalString),
                ("ManualDuplexPrint", ObjectParamKind.OptionalBool),
                ("PrintZoomColumn", ObjectParamKind.OptionalInt),
                ("PrintZoomRow", ObjectParamKind.OptionalInt),
                ("PrintZoomPaperWidth", ObjectParamKind.OptionalInt),
                ("PrintZoomPaperHeight", ObjectParamKind.OptionalInt))
                .WithEnums(("Range", "WdPrintOutRange"), ("Item", "WdPrintOutItem"), ("PageType", "WdPrintOutPages")),
            ["Word.PrintOut2000"] = new ObjectMethodTransform(
                ("Background", ObjectParamKind.OptionalBool),
                ("Append", ObjectParamKind.OptionalBool),
                ("OutputFileName", ObjectParamKind.OptionalString),
                ("From", ObjectParamKind.OptionalString),
                ("To", ObjectParamKind.OptionalString),
                ("Copies", ObjectParamKind.OptionalInt),
                ("Pages", ObjectParamKind.OptionalString),
                ("PrintToFile", ObjectParamKind.OptionalBool),
                ("Collate", ObjectParamKind.OptionalBool),
                ("FileName", ObjectParamKind.OptionalString),
                ("ManualDuplexPrint", ObjectParamKind.OptionalBool),
                ("PrintZoomColumn", ObjectParamKind.OptionalInt),
                ("PrintZoomRow", ObjectParamKind.OptionalInt),
                ("PrintZoomPaperWidth", ObjectParamKind.OptionalInt),
                ("PrintZoomPaperHeight", ObjectParamKind.OptionalInt))
                .WithEnums(("Range", "WdPrintOutRange"), ("Item", "WdPrintOutItem"), ("PageType", "WdPrintOutPages")),
            ["Word.Execute"] = new ObjectMethodTransform(
                ("FindText", ObjectParamKind.OptionalString),
                ("MatchCase", ObjectParamKind.OptionalBool),
                ("MatchWholeWord", ObjectParamKind.OptionalBool),
                ("MatchWildcards", ObjectParamKind.OptionalBool),
                ("MatchSoundsLike", ObjectParamKind.OptionalBool),
                ("MatchAllWordForms", ObjectParamKind.OptionalBool),
                ("Forward", ObjectParamKind.OptionalBool),
                ("Format", ObjectParamKind.OptionalBool),
                ("ReplaceWith", ObjectParamKind.OptionalString),
                ("MatchKashida", ObjectParamKind.OptionalBool),
                ("MatchDiacritics", ObjectParamKind.OptionalBool),
                ("MatchAlefHamza", ObjectParamKind.OptionalBool),
                ("MatchControl", ObjectParamKind.OptionalBool))
                .WithEnums(("Wrap", "WdFindWrap"), ("Replace", "WdReplace")),
            ["Word.Execute2007"] = new ObjectMethodTransform(
                ("FindText", ObjectParamKind.OptionalString),
                ("MatchCase", ObjectParamKind.OptionalBool),
                ("MatchWholeWord", ObjectParamKind.OptionalBool),
                ("MatchWildcards", ObjectParamKind.OptionalBool),
                ("MatchSoundsLike", ObjectParamKind.OptionalBool),
                ("MatchAllWordForms", ObjectParamKind.OptionalBool),
                ("Forward", ObjectParamKind.OptionalBool),
                ("Format", ObjectParamKind.OptionalBool),
                ("ReplaceWith", ObjectParamKind.OptionalString),
                ("MatchKashida", ObjectParamKind.OptionalBool),
                ("MatchDiacritics", ObjectParamKind.OptionalBool),
                ("MatchAlefHamza", ObjectParamKind.OptionalBool),
                ("MatchControl", ObjectParamKind.OptionalBool),
                ("MatchPrefix", ObjectParamKind.OptionalBool),
                ("MatchSuffix", ObjectParamKind.OptionalBool),
                ("MatchPhrase", ObjectParamKind.OptionalBool),
                ("IgnoreSpace", ObjectParamKind.OptionalBool),
                ("IgnorePunct", ObjectParamKind.OptionalBool))
                .WithEnums(("Wrap", "WdFindWrap"), ("Replace", "WdReplace")),
            ["Word.Collapse"] = new ObjectMethodTransform().WithEnums(("Direction", "WdCollapseDirection")),
            ["Word.Move"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits")),
            ["Word.MoveStart"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits")),
            ["Word.MoveEnd"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits")),
            ["Word.Delete"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits")),
            ["Word.GoTo"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt), ("Name", ObjectParamKind.OptionalString))
                .WithEnums(("What", "WdGoToItem"), ("Which", "WdGoToDirection")),
            ["Word.Protect"] = new(("NoReset", ObjectParamKind.OptionalBool), ("Password", ObjectParamKind.OptionalString), ("UseIRM", ObjectParamKind.OptionalBool), ("EnforceStyleLock", ObjectParamKind.OptionalBool)),
            ["Word.Unprotect"] = new(("Password", ObjectParamKind.OptionalString)),
            ["Word.CheckIn"] = new(("Comments", ObjectParamKind.OptionalString)),
            ["Word.CheckInWithVersion"] = new ObjectMethodTransform(("Comments", ObjectParamKind.OptionalString)).WithEnums(("VersionType", "WdCheckInVersionType")),
            ["Word.InsertFile"] = new(("ConfirmConversions", ObjectParamKind.OptionalBool), ("Link", ObjectParamKind.OptionalBool), ("Attachment", ObjectParamKind.OptionalBool)),
            ["Word.InsertBreak"] = new ObjectMethodTransform().WithEnums(("Type", "WdBreakType")),
            ["Word.Compare"] = new ObjectMethodTransform(("AuthorName", ObjectParamKind.OptionalString), ("DetectFormatChanges", ObjectParamKind.OptionalBool), ("IgnoreAllComparisonWarnings", ObjectParamKind.OptionalBool), ("AddToRecentFiles", ObjectParamKind.OptionalBool), ("RemovePersonalInformation", ObjectParamKind.OptionalBool), ("RemoveDateAndTime", ObjectParamKind.OptionalBool))
                .WithEnums(("CompareTarget", "WdCompareTarget")),
            ["Word.Tables.Add"] = new ObjectMethodTransform().WithEnums(("DefaultTableBehavior", "WdDefaultTableBehavior"), ("AutoFitBehavior", "WdAutoFitBehavior")),
            ["Word.PointsToPixels"] = new(("fVertical", ObjectParamKind.OptionalBool)),
            ["Word.PixelsToPoints"] = new(("fVertical", ObjectParamKind.OptionalBool)),
            ["Word.SortByHeadings"] = new ObjectMethodTransform(
                ("CaseSensitive", ObjectParamKind.OptionalBool),
                ("BidiSort", ObjectParamKind.OptionalBool),
                ("IgnoreThe", ObjectParamKind.OptionalBool),
                ("IgnoreKashida", ObjectParamKind.OptionalBool),
                ("IgnoreDiacritics", ObjectParamKind.OptionalBool),
                ("IgnoreHe", ObjectParamKind.OptionalBool))
                .WithEnums(("SortFieldType", "WdSortFieldType"), ("SortOrder", "WdSortOrder"), ("LanguageID", "WdLanguageID")),
            ["Word.Sort"] = new ObjectMethodTransform(
                ("ExcludeHeader", ObjectParamKind.OptionalBool),
                ("SortColumn", ObjectParamKind.OptionalBool),
                ("CaseSensitive", ObjectParamKind.OptionalBool),
                ("BidiSort", ObjectParamKind.OptionalBool),
                ("IgnoreThe", ObjectParamKind.OptionalBool),
                ("IgnoreKashida", ObjectParamKind.OptionalBool),
                ("IgnoreDiacritics", ObjectParamKind.OptionalBool),
                ("IgnoreHe", ObjectParamKind.OptionalBool),
                ("SubFieldNumber", ObjectParamKind.OptionalInt),
                ("SubFieldNumber2", ObjectParamKind.OptionalInt),
                ("SubFieldNumber3", ObjectParamKind.OptionalInt))
                .WithEnums(
                    ("SortFieldType", "WdSortFieldType"), ("SortOrder", "WdSortOrder"),
                    ("SortFieldType2", "WdSortFieldType"), ("SortOrder2", "WdSortOrder"),
                    ("SortFieldType3", "WdSortFieldType"), ("SortOrder3", "WdSortOrder"),
                    ("Separator", "WdSortSeparator"), ("LanguageID", "WdLanguageID")),
            ["Word.Sort2000"] = new ObjectMethodTransform(
                ("ExcludeHeader", ObjectParamKind.OptionalBool),
                ("SortColumn", ObjectParamKind.OptionalBool),
                ("CaseSensitive", ObjectParamKind.OptionalBool),
                ("BidiSort", ObjectParamKind.OptionalBool),
                ("IgnoreThe", ObjectParamKind.OptionalBool),
                ("IgnoreKashida", ObjectParamKind.OptionalBool),
                ("IgnoreDiacritics", ObjectParamKind.OptionalBool),
                ("IgnoreHe", ObjectParamKind.OptionalBool))
                .WithEnums(
                    ("SortFieldType", "WdSortFieldType"), ("SortOrder", "WdSortOrder"),
                    ("SortFieldType2", "WdSortFieldType"), ("SortOrder2", "WdSortOrder"),
                    ("SortFieldType3", "WdSortFieldType"), ("SortOrder3", "WdSortOrder"),
                    ("Separator", "WdSortSeparator"), ("LanguageID", "WdLanguageID")),
            ["Word.SortOld"] = new ObjectMethodTransform(
                ("ExcludeHeader", ObjectParamKind.OptionalBool),
                ("SortColumn", ObjectParamKind.OptionalBool),
                ("CaseSensitive", ObjectParamKind.OptionalBool))
                .WithEnums(
                    ("SortFieldType", "WdSortFieldType"), ("SortOrder", "WdSortOrder"),
                    ("SortFieldType2", "WdSortFieldType"), ("SortOrder2", "WdSortOrder"),
                    ("SortFieldType3", "WdSortFieldType"), ("SortOrder3", "WdSortOrder"),
                    ("Separator", "WdSortSeparator"), ("LanguageID", "WdLanguageID")),
            ["Word.MoveLeft"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.MoveRight"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.MoveUp"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.MoveDown"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.HomeKey"] = new ObjectMethodTransform().WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.EndKey"] = new ObjectMethodTransform().WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.StartOf"] = new ObjectMethodTransform().WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.EndOf"] = new ObjectMethodTransform().WithEnums(("Unit", "WdUnits"), ("Extend", "WdMovementType")),
            ["Word.Next"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits")),
            ["Word.Previous"] = new ObjectMethodTransform(("Count", ObjectParamKind.OptionalInt)).WithEnums(("Unit", "WdUnits")),
            ["Word.Expand"] = new ObjectMethodTransform().WithEnums(("Unit", "WdUnits")),
            ["Word.LargeScroll"] = new(("Down", ObjectParamKind.OptionalInt), ("Up", ObjectParamKind.OptionalInt), ("ToRight", ObjectParamKind.OptionalInt), ("ToLeft", ObjectParamKind.OptionalInt)),
            ["Word.SmallScroll"] = new(("Down", ObjectParamKind.OptionalInt), ("Up", ObjectParamKind.OptionalInt), ("ToRight", ObjectParamKind.OptionalInt), ("ToLeft", ObjectParamKind.OptionalInt)),
            ["Word.PageScroll"] = new(("Down", ObjectParamKind.OptionalInt), ("Up", ObjectParamKind.OptionalInt)),

            ["Word.PointsToPixels"] = new(("fVertical", ObjectParamKind.OptionalBool)),
            ["Word.PixelsToPoints"] = new(("fVertical", ObjectParamKind.OptionalBool)),
            ["Word.ComputeStatistics"] = new(("IncludeFootnotesAndEndnotes", ObjectParamKind.OptionalBool)),
            ["Word.Undo"] = new(("Times", ObjectParamKind.OptionalInt)),
            ["Word.Redo"] = new(("Times", ObjectParamKind.OptionalInt)),
            ["Word.Repeat"] = new(("Times", ObjectParamKind.OptionalInt)),
            ["Word.Protect2002"] = new(("NoReset", ObjectParamKind.OptionalBool), ("Password", ObjectParamKind.OptionalString)),
            ["Word.Compare2002"] = new ObjectMethodTransform(("AuthorName", ObjectParamKind.OptionalString), ("DetectFormatChanges", ObjectParamKind.OptionalBool), ("IgnoreAllComparisonWarnings", ObjectParamKind.OptionalBool), ("AddToRecentFiles", ObjectParamKind.OptionalBool))
                .WithEnums(("CompareTarget", "WdCompareTarget")),
            ["Word.OpenNoRepairDialog"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("ConfirmConversions", ObjectParamKind.OptionalBool),
                ("ReadOnly", ObjectParamKind.OptionalBool),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("PasswordDocument", ObjectParamKind.OptionalString),
                ("PasswordTemplate", ObjectParamKind.OptionalString),
                ("Revert", ObjectParamKind.OptionalBool),
                ("WritePasswordDocument", ObjectParamKind.OptionalString),
                ("WritePasswordTemplate", ObjectParamKind.OptionalString),
                ("Encoding", ObjectParamKind.OptionalInt),
                ("Visible", ObjectParamKind.OptionalBool),
                ("OpenAndRepair", ObjectParamKind.OptionalBool),
                ("NoEncodingDialog", ObjectParamKind.OptionalBool))
                .WithEnums(("Format", "WdOpenFormat"), ("DocumentDirection", "WdDocumentDirection")),
            ["Word.SaveAs2000"] = new ObjectMethodTransform(
                ("FileName", ObjectParamKind.OptionalString),
                ("LockComments", ObjectParamKind.OptionalBool),
                ("Password", ObjectParamKind.OptionalString),
                ("AddToRecentFiles", ObjectParamKind.OptionalBool),
                ("WritePassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("EmbedTrueTypeFonts", ObjectParamKind.OptionalBool),
                ("SaveNativePictureFormat", ObjectParamKind.OptionalBool),
                ("SaveFormsData", ObjectParamKind.OptionalBool),
                ("SaveAsAOCELetter", ObjectParamKind.OptionalBool))
                .WithEnums(("FileFormat", "WdSaveFormat")),
            ["Word.PrintOutOld"] = new ObjectMethodTransform(
                ("Background", ObjectParamKind.OptionalBool),
                ("Append", ObjectParamKind.OptionalBool),
                ("OutputFileName", ObjectParamKind.OptionalString),
                ("From", ObjectParamKind.OptionalString),
                ("To", ObjectParamKind.OptionalString),
                ("Copies", ObjectParamKind.OptionalInt),
                ("Pages", ObjectParamKind.OptionalString),
                ("PrintToFile", ObjectParamKind.OptionalBool),
                ("Collate", ObjectParamKind.OptionalBool),
                ("FileName", ObjectParamKind.OptionalString),
                ("ManualDuplexPrint", ObjectParamKind.OptionalBool))
                .WithEnums(("Range", "WdPrintOutRange"), ("Item", "WdPrintOutItem"), ("PageType", "WdPrintOutPages")),
            ["Word.ExecuteOld"] = new ObjectMethodTransform(
                ("FindText", ObjectParamKind.OptionalString),
                ("MatchCase", ObjectParamKind.OptionalBool),
                ("MatchWholeWord", ObjectParamKind.OptionalBool),
                ("MatchWildcards", ObjectParamKind.OptionalBool),
                ("MatchSoundsLike", ObjectParamKind.OptionalBool),
                ("MatchAllWordForms", ObjectParamKind.OptionalBool),
                ("Forward", ObjectParamKind.OptionalBool),
                ("Format", ObjectParamKind.OptionalBool),
                ("ReplaceWith", ObjectParamKind.OptionalString))
                .WithEnums(("Wrap", "WdFindWrap"), ("Replace", "WdReplace")),
            ["Word.CheckSpelling"] = new(("IgnoreUppercase", ObjectParamKind.OptionalBool), ("AlwaysSuggest", ObjectParamKind.OptionalBool)),
            ["Word.GetSpellingSuggestions"] = new ObjectMethodTransform(("IgnoreUppercase", ObjectParamKind.OptionalBool))
                .WithEnums(("SuggestionMode", "WdSpellingWordType")),
            ["Word.ConvertToTable"] = new ObjectMethodTransform(
                ("NumRows", ObjectParamKind.OptionalInt),
                ("NumColumns", ObjectParamKind.OptionalInt),
                ("InitialColumnWidth", ObjectParamKind.OptionalInt),
                ("ApplyBorders", ObjectParamKind.OptionalBool),
                ("ApplyShading", ObjectParamKind.OptionalBool),
                ("ApplyFont", ObjectParamKind.OptionalBool),
                ("ApplyColor", ObjectParamKind.OptionalBool),
                ("ApplyHeadingRows", ObjectParamKind.OptionalBool),
                ("ApplyLastRow", ObjectParamKind.OptionalBool),
                ("ApplyFirstColumn", ObjectParamKind.OptionalBool),
                ("ApplyLastColumn", ObjectParamKind.OptionalBool),
                ("AutoFit", ObjectParamKind.OptionalBool))
                .WithEnums(("Format", "WdTableFormat"), ("AutoFitBehavior", "WdAutoFitBehavior"), ("DefaultTableBehavior", "WdDefaultTableBehavior")),
            ["Word.ConvertToText"] = new(("NestedTables", ObjectParamKind.OptionalBool)),
            ["Word.InsertRows"] = new(("NumRows", ObjectParamKind.OptionalInt)),
            ["Word.InsertRowsBelow"] = new(("NumRows", ObjectParamKind.OptionalInt)),
            ["Word.InsertRowsAbove"] = new(("NumRows", ObjectParamKind.OptionalInt)),
            ["Word.Cell.Delete"] = new ObjectMethodTransform().WithEnums(("ShiftCells", "WdDeleteCells")),
            ["Word.Show"] = new(("TimeOut", ObjectParamKind.OptionalInt)),
            ["Word.Display"] = new(("TimeOut", ObjectParamKind.OptionalInt)),
            ["Word.SendFax"] = new(("Subject", ObjectParamKind.OptionalString)),
            ["Word.Document.CheckIn"] = new(("Comments", ObjectParamKind.OptionalString)),
            ["Word.Documents.Save"] = new ObjectMethodTransform(("NoPrompt", ObjectParamKind.OptionalBool)).WithEnums(("OriginalFormat", "WdOriginalFormat")),
            ["Word.Variables.Add"] = new(("Value", ObjectParamKind.OptionalString)),
            ["Word.Document.Merge"] = new ObjectMethodTransform(("AuthorName", ObjectParamKind.OptionalString), ("DetectFormatChanges", ObjectParamKind.OptionalBool), ("IgnoreAllComparisonWarnings", ObjectParamKind.OptionalBool), ("AddToRecentFiles", ObjectParamKind.OptionalBool))
                .WithEnums(("MergeTarget", "WdMergeTarget"), ("UseFormattingFrom", "WdUseFormattingFrom")),
            ["Word.Document.SendForReview"] = new(("Recipients", ObjectParamKind.OptionalString), ("Subject", ObjectParamKind.OptionalString), ("ShowMessage", ObjectParamKind.OptionalBool), ("IncludeAttachment", ObjectParamKind.OptionalBool)),
            ["Word.Document.ReplyWithChanges"] = new(("ShowMessage", ObjectParamKind.OptionalBool)),
            ["Word.Document.SetPasswordEncryptionOptions"] = new(("PasswordEncryptionFileProperties", ObjectParamKind.OptionalBool)),
            ["Word.Document.SendFaxOverInternet"] = new(("Recipients", ObjectParamKind.OptionalString), ("Subject", ObjectParamKind.OptionalString), ("ShowMessage", ObjectParamKind.OptionalBool)),
            ["Word.Document.SelectAllEditableRanges"] = new(("EditorID", ObjectParamKind.OptionalString)),
            ["Word.Document.DeleteAllEditableRanges"] = new(("EditorID", ObjectParamKind.OptionalString)),
            ["Word.Range.InsertXML"] = new(("Transform", ObjectParamKind.OptionalString)),
            ["Word.Windows.Arrange"] = new ObjectMethodTransform().WithEnums(("ArrangeStyle", "WdArrangeStyle")),


            // ================= EXCEL =================
            ["Excel.Comment.Text"] = new(("Text", ObjectParamKind.OptionalString), ("Start", ObjectParamKind.OptionalInt), ("Overwrite", ObjectParamKind.OptionalBool)),
            ["Excel.Range.Merge"] = new(("Across", ObjectParamKind.OptionalBool)),
            ["Excel.Range.NoteText"] = new(("Text", ObjectParamKind.OptionalString), ("Start", ObjectParamKind.OptionalInt), ("Length", ObjectParamKind.OptionalInt)),
            ["Excel.Workbook.MergeWorkbook"] = new(("Filename", ObjectParamKind.OptionalString)),
            ["Excel.Workbook.FollowHyperlink"] = new(("SubAddress", ObjectParamKind.OptionalString), ("NewWindow", ObjectParamKind.OptionalBool), ("AddHistory", ObjectParamKind.OptionalBool), ("HeaderInfo", ObjectParamKind.OptionalString)),
            ["Excel.QueryTables.Add"] = new(("Sql", ObjectParamKind.OptionalString)),
            ["Excel.AllowEditRanges.Add"] = new(("Password", ObjectParamKind.OptionalString)),
            ["Excel.XmlMaps.Add"] = new(("RootElementName", ObjectParamKind.OptionalString)),
            ["Excel.Close"] = new(("SaveChanges", ObjectParamKind.OptionalBool), ("Filename", ObjectParamKind.OptionalString), ("RouteWorkbook", ObjectParamKind.OptionalBool)),
            ["Excel.Open"] = new ObjectMethodTransform(
                ("UpdateLinks", ObjectParamKind.OptionalInt),
                ("ReadOnly", ObjectParamKind.OptionalBool),
                ("Password", ObjectParamKind.OptionalString),
                ("WriteResPassword", ObjectParamKind.OptionalString),
                ("IgnoreReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("Delimiter", ObjectParamKind.OptionalString),
                ("Editable", ObjectParamKind.OptionalBool),
                ("Notify", ObjectParamKind.OptionalBool),
                ("Converter", ObjectParamKind.OptionalInt),
                ("AddToMru", ObjectParamKind.OptionalBool),
                ("Local", ObjectParamKind.OptionalBool))
                .WithEnums(("Origin", "XlPlatform"), ("CorruptLoad", "XlCorruptLoad")),
            ["Excel.SaveAs"] = new ObjectMethodTransform(
                ("Filename", ObjectParamKind.OptionalString),
                ("Password", ObjectParamKind.OptionalString),
                ("WriteResPassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("CreateBackup", ObjectParamKind.OptionalBool),
                ("AddToMru", ObjectParamKind.OptionalBool),
                ("TextCodepage", ObjectParamKind.OptionalInt),
                ("Local", ObjectParamKind.OptionalBool))
                .WithEnums(("FileFormat", "XlFileFormat"), ("ConflictResolution", "XlSaveConflictResolution")),
            ["Excel.PrintOut"] = new(
                ("From", ObjectParamKind.OptionalInt),
                ("To", ObjectParamKind.OptionalInt),
                ("Copies", ObjectParamKind.OptionalInt),
                ("Preview", ObjectParamKind.OptionalBool),
                ("ActivePrinter", ObjectParamKind.OptionalString),
                ("PrintToFile", ObjectParamKind.OptionalBool),
                ("Collate", ObjectParamKind.OptionalBool),
                ("PrToFileName", ObjectParamKind.OptionalString),
                ("IgnorePrintAreas", ObjectParamKind.OptionalBool)),
            ["Excel.ExportAsFixedFormat"] = new ObjectMethodTransform(
                ("Filename", ObjectParamKind.OptionalString),
                ("IncludeDocProperties", ObjectParamKind.OptionalBool),
                ("IgnorePrintAreas", ObjectParamKind.OptionalBool),
                ("From", ObjectParamKind.OptionalInt),
                ("To", ObjectParamKind.OptionalInt),
                ("OpenAfterPublish", ObjectParamKind.OptionalBool))
                .WithEnums(("Quality", "XlFixedFormatQuality")),
            ["Excel.Protect"] = new(
                ("Password", ObjectParamKind.OptionalString),
                ("DrawingObjects", ObjectParamKind.OptionalBool),
                ("Contents", ObjectParamKind.OptionalBool),
                ("Scenarios", ObjectParamKind.OptionalBool),
                ("UserInterfaceOnly", ObjectParamKind.OptionalBool),
                ("AllowFormattingCells", ObjectParamKind.OptionalBool),
                ("AllowFormattingColumns", ObjectParamKind.OptionalBool),
                ("AllowFormattingRows", ObjectParamKind.OptionalBool),
                ("AllowInsertingColumns", ObjectParamKind.OptionalBool),
                ("AllowInsertingRows", ObjectParamKind.OptionalBool),
                ("AllowInsertingHyperlinks", ObjectParamKind.OptionalBool),
                ("AllowDeletingColumns", ObjectParamKind.OptionalBool),
                ("AllowDeletingRows", ObjectParamKind.OptionalBool),
                ("AllowSorting", ObjectParamKind.OptionalBool),
                ("AllowFiltering", ObjectParamKind.OptionalBool),
                ("AllowUsingPivotTables", ObjectParamKind.OptionalBool),
                ("Structure", ObjectParamKind.OptionalBool),
                ("Windows", ObjectParamKind.OptionalBool)),
            ["Excel.Unprotect"] = new(("Password", ObjectParamKind.OptionalString)),
            ["Excel.Select"] = new(("Replace", ObjectParamKind.OptionalBool)),
            ["Excel.Range.Delete"] = new ObjectMethodTransform().WithEnums(("Shift", "XlDeleteShiftDirection")),
            ["Excel.Range.Insert"] = new ObjectMethodTransform().WithEnums(("Shift", "XlInsertShiftDirection"), ("CopyOrigin", "XlInsertFormatOrigin")),
            ["Excel.PasteSpecial"] = new(("SkipBlanks", ObjectParamKind.OptionalBool), ("Transpose", ObjectParamKind.OptionalBool)),
            ["Excel.Subtotal"] = new(("TotalList", ObjectParamKind.IntArray), ("Replace", ObjectParamKind.OptionalBool), ("PageBreaks", ObjectParamKind.OptionalBool)),
            ["Excel.AddComment"] = new(("Text", ObjectParamKind.OptionalString)),
            ["Excel.CheckIn"] = new(("SaveChanges", ObjectParamKind.OptionalBool), ("Comments", ObjectParamKind.OptionalString), ("MakePublic", ObjectParamKind.OptionalBool)),
            ["Excel.CheckSpelling"] = new(("CustomDictionary", ObjectParamKind.OptionalString), ("IgnoreUppercase", ObjectParamKind.OptionalBool), ("AlwaysSuggest", ObjectParamKind.OptionalBool), ("SpellLang", ObjectParamKind.OptionalInt)),
            ["Excel.Find"] = new ObjectMethodTransform(("MatchCase", ObjectParamKind.OptionalBool), ("MatchByte", ObjectParamKind.OptionalBool))
                .WithEnums(("LookIn", "XlFindLookIn"), ("LookAt", "XlLookAt"), ("SearchOrder", "XlSearchOrder")),
            ["Excel.Replace"] = new ObjectMethodTransform(("MatchCase", ObjectParamKind.OptionalBool), ("MatchByte", ObjectParamKind.OptionalBool))
                .WithEnums(("LookAt", "XlLookAt"), ("SearchOrder", "XlSearchOrder")),
            ["Excel.AutoFilter"] = new(("Field", ObjectParamKind.OptionalInt), ("VisibleDropDown", ObjectParamKind.OptionalBool)),
            ["Excel._Open"] = new ObjectMethodTransform(
                ("UpdateLinks", ObjectParamKind.OptionalInt),
                ("ReadOnly", ObjectParamKind.OptionalBool),
                ("Password", ObjectParamKind.OptionalString),
                ("WriteResPassword", ObjectParamKind.OptionalString),
                ("IgnoreReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("Delimiter", ObjectParamKind.OptionalString),
                ("Editable", ObjectParamKind.OptionalBool),
                ("Notify", ObjectParamKind.OptionalBool),
                ("Converter", ObjectParamKind.OptionalInt),
                ("AddToMru", ObjectParamKind.OptionalBool))
                .WithEnums(("Origin", "XlPlatform")),
            ["Excel._SaveAs"] = new ObjectMethodTransform(
                ("Filename", ObjectParamKind.OptionalString),
                ("Password", ObjectParamKind.OptionalString),
                ("WriteResPassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("CreateBackup", ObjectParamKind.OptionalBool),
                ("AddToMru", ObjectParamKind.OptionalBool),
                ("TextCodepage", ObjectParamKind.OptionalInt),
                ("Local", ObjectParamKind.OptionalBool))
                .WithEnums(("FileFormat", "XlFileFormat"), ("ConflictResolution", "XlSaveConflictResolution")),
            ["Excel.SaveCopyAs"] = new(("Filename", ObjectParamKind.OptionalString)),
            ["Excel.UnprotectSharing"] = new(("SharingPassword", ObjectParamKind.OptionalString)),
            ["Excel.ProtectSharing"] = new ObjectMethodTransform(
                ("Filename", ObjectParamKind.OptionalString),
                ("Password", ObjectParamKind.OptionalString),
                ("WriteResPassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("CreateBackup", ObjectParamKind.OptionalBool),
                ("SharingPassword", ObjectParamKind.OptionalString))
                .WithEnums(("FileFormat", "XlFileFormat")),
            ["Excel._ProtectSharing"] = new(
                ("Filename", ObjectParamKind.OptionalString),
                ("Password", ObjectParamKind.OptionalString),
                ("WriteResPassword", ObjectParamKind.OptionalString),
                ("ReadOnlyRecommended", ObjectParamKind.OptionalBool),
                ("CreateBackup", ObjectParamKind.OptionalBool),
                ("SharingPassword", ObjectParamKind.OptionalString)),
            ["Excel.CheckInWithVersion"] = new(("SaveChanges", ObjectParamKind.OptionalBool), ("Comments", ObjectParamKind.OptionalString), ("MakePublic", ObjectParamKind.OptionalBool)),
            ["Excel._ExportAsFixedFormat"] = new ObjectMethodTransform(
                ("Filename", ObjectParamKind.OptionalString),
                ("IncludeDocProperties", ObjectParamKind.OptionalBool),
                ("IgnorePrintAreas", ObjectParamKind.OptionalBool),
                ("From", ObjectParamKind.OptionalInt),
                ("To", ObjectParamKind.OptionalInt),
                ("OpenAfterPublish", ObjectParamKind.OptionalBool))
                .WithEnums(("Quality", "XlFixedFormatQuality")),
            ["Excel._PrintOut"] = new(("From", ObjectParamKind.OptionalInt), ("To", ObjectParamKind.OptionalInt), ("Copies", ObjectParamKind.OptionalInt), ("Preview", ObjectParamKind.OptionalBool), ("ActivePrinter", ObjectParamKind.OptionalString), ("PrintToFile", ObjectParamKind.OptionalBool), ("Collate", ObjectParamKind.OptionalBool), ("PrToFileName", ObjectParamKind.OptionalString)),
            ["Excel.__PrintOut"] = new(("From", ObjectParamKind.OptionalInt), ("To", ObjectParamKind.OptionalInt), ("Copies", ObjectParamKind.OptionalInt), ("Preview", ObjectParamKind.OptionalBool), ("ActivePrinter", ObjectParamKind.OptionalString), ("PrintToFile", ObjectParamKind.OptionalBool), ("Collate", ObjectParamKind.OptionalBool)),
            ["Excel.ClearContents"] = new(("RemoveControls", ObjectParamKind.OptionalBool)),
            ["Excel.QueryTable.Refresh"] = new(("BackgroundQuery", ObjectParamKind.OptionalBool)),
            ["Excel.Sheets.Add"] = new(("Count", ObjectParamKind.OptionalInt)),
            ["Excel.Sheets.Add2"] = new(("Count", ObjectParamKind.OptionalInt)),
            ["Excel.Charts.Add"] = new(("Count", ObjectParamKind.OptionalInt)),
            ["Excel.Charts.Add2"] = new(("Count", ObjectParamKind.OptionalInt)),
            ["Excel.ListRows.Add"] = new(("Position", ObjectParamKind.OptionalInt), ("AlwaysInsert", ObjectParamKind.OptionalBool)),
            ["Excel.ListColumns.Add"] = new(("Position", ObjectParamKind.OptionalInt)),
            ["Excel.XmlMap.Import"] = new(("Overwrite", ObjectParamKind.OptionalBool)),
            ["Excel.XmlMap.ImportXml"] = new(("Overwrite", ObjectParamKind.OptionalBool)),
            ["Excel.XmlMap.Export"] = new(("Overwrite", ObjectParamKind.OptionalBool)),

            // ================= POWERPOINT =================
            ["PowerPoint.NamedSlideShows.Add"] = new(("safeArrayOfSlideIDs", ObjectParamKind.IntArray)),
            ["PowerPoint.AddSection"] = new(("sectionName", ObjectParamKind.OptionalString)),
            ["PowerPoint.CheckIn"] = new(("Comments", ObjectParamKind.OptionalString), ("MakePublic", ObjectParamKind.OptionalBool)),
            ["PowerPoint.CheckInWithVersion"] = new(("Comments", ObjectParamKind.OptionalString), ("MakePublic", ObjectParamKind.OptionalBool)),
            ["PowerPoint.SendForReview"] = new(("IncludeAttachment", ObjectParamKind.OptionalBool)),
            ["PowerPoint.Export"] = new(("FilterName", ObjectParamKind.OptionalString), ("Interactive", ObjectParamKind.OptionalBool)),
            ["PowerPoint.Run"] = new(("safeArrayOfParams", ObjectParamKind.ObjectArray)),

            // ================= OUTLOOK =================
            ["Outlook.Logon"] = new(("Profile", ObjectParamKind.OptionalString), ("Password", ObjectParamKind.OptionalString), ("ShowDialog", ObjectParamKind.OptionalBool), ("NewSession", ObjectParamKind.OptionalBool)),
            ["Outlook.GetFolderFromID"] = new(("EntryIDStore", ObjectParamKind.OptionalString)),
            ["Outlook.GetItemFromID"] = new(("EntryIDStore", ObjectParamKind.OptionalString)),
            ["Outlook.OpenSharedFolder"] = new(("Name", ObjectParamKind.OptionalString), ("DownloadAttachments", ObjectParamKind.OptionalBool), ("UseTTL", ObjectParamKind.OptionalBool)),
            ["Outlook.AdvancedSearch"] = new(("Filter", ObjectParamKind.OptionalString), ("SearchSubFolders", ObjectParamKind.OptionalBool), ("Tag", ObjectParamKind.OptionalString)),
            ["Outlook.Display"] = new(("Modal", ObjectParamKind.OptionalBool)),
            ["Outlook.SaveAs"] = new ObjectMethodTransform().WithEnums(("Type", "OlSaveAsType")),
            ["Outlook.Save"] = new(("ShowProgress", ObjectParamKind.OptionalBool)),
            ["Outlook.Execute"] = new(("ShowProgress", ObjectParamKind.OptionalBool), ("IncludeSubfolders", ObjectParamKind.OptionalBool)),
            ["Outlook.GetProperties"] = new(ObjectParamKind.ObjectArray, ("SchemaNames", ObjectParamKind.StringVariantArray)),
            ["Outlook.SetProperties"] = new(ObjectParamKind.ObjectArray, ("SchemaNames", ObjectParamKind.StringVariantArray), ("Values", ObjectParamKind.ObjectArray)),
            ["Outlook.DeleteProperties"] = new(ObjectParamKind.ObjectArray, ("SchemaNames", ObjectParamKind.StringVariantArray)),
            ["Outlook.GetTable"] = new ObjectMethodTransform(("Filter", ObjectParamKind.OptionalString)).WithEnums(("TableContents", "OlTableContents")),
            ["Outlook.AddToFavorites"] = new(("fNoUI", ObjectParamKind.OptionalBool), ("Name", ObjectParamKind.OptionalString)),
            ["Outlook.Sort"] = new(("Descending", ObjectParamKind.OptionalBool)),
            ["Outlook.Find"] = new(("Custom", ObjectParamKind.OptionalBool)),
            ["Outlook.Respond"] = new(("fNoUI", ObjectParamKind.OptionalBool), ("fAdditionalTextDialog", ObjectParamKind.OptionalBool)),
            ["Outlook.FreeBusy"] = new(("CompleteFormat", ObjectParamKind.OptionalBool)),
            ["Outlook.GetFreeBusy"] = new(("CompleteFormat", ObjectParamKind.OptionalBool)),

            // ================= ACCESS =================
            ["Access.OpenForm"] = new(("FormName", ObjectParamKind.OptionalString), ("FilterName", ObjectParamKind.OptionalString), ("WhereCondition", ObjectParamKind.OptionalString)),
            ["Access.OpenReport"] = new(("ReportName", ObjectParamKind.OptionalString), ("FilterName", ObjectParamKind.OptionalString), ("WhereCondition", ObjectParamKind.OptionalString)),
            ["Access.OpenQuery"] = new(("QueryName", ObjectParamKind.OptionalString)),
            ["Access.OpenTable"] = new(("TableName", ObjectParamKind.OptionalString)),
            ["Access.OpenView"] = new(("ViewName", ObjectParamKind.OptionalString)),
            ["Access.OpenDiagram"] = new(("DiagramName", ObjectParamKind.OptionalString)),
            ["Access.OpenStoredProcedure"] = new(("ProcedureName", ObjectParamKind.OptionalString)),
            ["Access.OpenFunction"] = new(("FunctionName", ObjectParamKind.OptionalString)),
            ["Access.OpenModule"] = new(("ModuleName", ObjectParamKind.OptionalString), ("ProcedureName", ObjectParamKind.OptionalString)),
            ["Access.Close"] = new(("ObjectName", ObjectParamKind.OptionalString)),
            ["Access.DeleteObject"] = new(("ObjectName", ObjectParamKind.OptionalString)),
            ["Access.Rename"] = new(("NewName", ObjectParamKind.OptionalString), ("OldName", ObjectParamKind.OptionalString)),
            ["Access.RunSQL"] = new(("SQLStatement", ObjectParamKind.OptionalString), ("UseTransaction", ObjectParamKind.OptionalBool)),
            ["Access.RunMacro"] = new(("MacroName", ObjectParamKind.OptionalString), ("RepeatCount", ObjectParamKind.OptionalInt), ("RepeatExpression", ObjectParamKind.OptionalString)),
            ["Access.SelectObject"] = new(("ObjectName", ObjectParamKind.OptionalString), ("InDatabaseWindow", ObjectParamKind.OptionalBool)),
            ["Access.SetWarnings"] = new(("WarningsOn", ObjectParamKind.OptionalBool)),
            ["Access.Hourglass"] = new(("HourglassOn", ObjectParamKind.OptionalBool)),
            ["Access.Echo"] = new(("EchoOn", ObjectParamKind.OptionalBool), ("StatusBarText", ObjectParamKind.OptionalString)),
            ["Access.MoveSize"] = new(("Right", ObjectParamKind.OptionalInt), ("Down", ObjectParamKind.OptionalInt), ("Width", ObjectParamKind.OptionalInt), ("Height", ObjectParamKind.OptionalInt)),
            ["Access.PrintOut"] = new(("PageFrom", ObjectParamKind.OptionalInt), ("PageTo", ObjectParamKind.OptionalInt), ("Copies", ObjectParamKind.OptionalInt), ("CollateCopies", ObjectParamKind.OptionalBool)),
            ["Access.OutputTo"] = new(("ObjectName", ObjectParamKind.OptionalString), ("OutputFormat", ObjectParamKind.OptionalString), ("OutputFile", ObjectParamKind.OptionalString), ("AutoStart", ObjectParamKind.OptionalBool), ("TemplateFile", ObjectParamKind.OptionalString)),
            ["Access.ApplyFilter"] = new(("FilterName", ObjectParamKind.OptionalString), ("WhereCondition", ObjectParamKind.OptionalString), ("ControlName", ObjectParamKind.OptionalString)),
            ["Access.SetFilter"] = new(("FilterName", ObjectParamKind.OptionalString), ("WhereCondition", ObjectParamKind.OptionalString), ("ControlName", ObjectParamKind.OptionalString)),
            ["Access.SetOrderBy"] = new(("OrderBy", ObjectParamKind.OptionalString), ("ControlName", ObjectParamKind.OptionalString)),
            ["Access.Form.Move"] = new(("Left", ObjectParamKind.OptionalInt), ("Top", ObjectParamKind.OptionalInt), ("Width", ObjectParamKind.OptionalInt), ("Height", ObjectParamKind.OptionalInt)),
            ["Access.DLookup"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DCount"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DSum"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DMin"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DMax"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DAvg"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DLast"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DVar"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DVarP"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DStDev"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DStDevP"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.DFirst"] = new(("Criteria", ObjectParamKind.OptionalString)),
            ["Access.GoToControl"] = new(("ControlName", ObjectParamKind.OptionalString)),
            ["Access.GoToPage"] = new(("PageNumber", ObjectParamKind.OptionalInt), ("Right", ObjectParamKind.OptionalInt), ("Down", ObjectParamKind.OptionalInt)),
            ["Access.DoCmd.Save"] = new(("ObjectName", ObjectParamKind.OptionalString)),
            ["Access.RepaintObject"] = new(("ObjectName", ObjectParamKind.OptionalString)),
            ["Access.OpenReportOld0"] = new(("ReportName", ObjectParamKind.OptionalString), ("FilterName", ObjectParamKind.OptionalString), ("WhereCondition", ObjectParamKind.OptionalString)),
            ["Access.TransferSpreadsheet"] = new(("TableName", ObjectParamKind.OptionalString), ("FileName", ObjectParamKind.OptionalString), ("HasFieldNames", ObjectParamKind.OptionalBool), ("Range", ObjectParamKind.OptionalString), ("UseOA", ObjectParamKind.OptionalBool)),
            ["Access.TransferText"] = new(("SpecificationName", ObjectParamKind.OptionalString), ("TableName", ObjectParamKind.OptionalString), ("FileName", ObjectParamKind.OptionalString), ("HasFieldNames", ObjectParamKind.OptionalBool), ("HTMLTableName", ObjectParamKind.OptionalString), ("CodePage", ObjectParamKind.OptionalInt)),
            ["Access.SendObject"] = new(("ObjectName", ObjectParamKind.OptionalString), ("OutputFormat", ObjectParamKind.OptionalString), ("To", ObjectParamKind.OptionalString), ("Cc", ObjectParamKind.OptionalString), ("Bcc", ObjectParamKind.OptionalString), ("Subject", ObjectParamKind.OptionalString), ("MessageText", ObjectParamKind.OptionalString), ("EditMessage", ObjectParamKind.OptionalBool), ("TemplateFile", ObjectParamKind.OptionalString)),
            ["Access.CopyObject"] = new(("DestinationDatabase", ObjectParamKind.OptionalString), ("NewName", ObjectParamKind.OptionalString), ("SourceObjectName", ObjectParamKind.OptionalString)),
            ["Access.RunSavedImportExport"] = new(("SavedImportExportName", ObjectParamKind.OptionalString)),
            ["Access.RunDataMacro"] = new(("MacroName", ObjectParamKind.OptionalString)),
            ["Access.DoCmd.Requery"] = new(("ControlName", ObjectParamKind.OptionalString)),
            ["Access.DoCmd.LockNavigationPane"] = new(("Lock", ObjectParamKind.OptionalBool)),
            ["Access.DoCmd.NavigateTo"] = new(("Category", ObjectParamKind.OptionalString), ("Group", ObjectParamKind.OptionalString)),
            ["Access.Application.CreateForm"] = new(("Database", ObjectParamKind.OptionalString), ("FormTemplate", ObjectParamKind.OptionalString)),
            ["Access.Application.CreateReport"] = new(("Database", ObjectParamKind.OptionalString), ("ReportTemplate", ObjectParamKind.OptionalString)),
            ["Access.Application.NewAccessProject"] = new(("Connect", ObjectParamKind.OptionalString)),
            ["Access.Application.CreateAccessProject"] = new(("Connect", ObjectParamKind.OptionalString)),
            ["Access.Application.PlainText"] = new(("RichText", ObjectParamKind.OptionalString), ("Length", ObjectParamKind.OptionalInt)),
            ["Access.Application.HtmlEncode"] = new(("PlainText", ObjectParamKind.OptionalString), ("Length", ObjectParamKind.OptionalInt)),

            // ================= ACCESS (DAO) =================
            ["DAO.OpenDatabase"] = new(("Options", ObjectParamKind.OptionalBool), ("ReadOnly", ObjectParamKind.OptionalBool), ("Connect", ObjectParamKind.OptionalString)),
            ["DAO.OpenRecordset"] = new ObjectMethodTransform(("Options", ObjectParamKind.OptionalInt)).WithEnums(("Type", "RecordsetTypeEnum"), ("LockEdit", "LockTypeEnum")),
            ["DAO.Execute"] = new(("Options", ObjectParamKind.OptionalInt)),
            ["DAO.CreateQueryDef"] = new(("Name", ObjectParamKind.OptionalString), ("SQLText", ObjectParamKind.OptionalString)),
            ["DAO.CreateField"] = new(("Name", ObjectParamKind.OptionalString), ("Type", ObjectParamKind.OptionalInt), ("Size", ObjectParamKind.OptionalInt)),
            ["DAO.CreateIndex"] = new(("Name", ObjectParamKind.OptionalString)),
            ["DAO.CreateDynaset"] = new(("Options", ObjectParamKind.OptionalInt), ("Inconsistent", ObjectParamKind.OptionalBool)),
            ["DAO.CreateSnapshot"] = new(("Options", ObjectParamKind.OptionalInt)),
            ["DAO.OpenTable"] = new(("Options", ObjectParamKind.OptionalInt)),
            ["DAO.Synchronize"] = new(("ExchangeType", ObjectParamKind.OptionalInt)),
            ["DAO.MakeReplica"] = new(("Options", ObjectParamKind.OptionalInt)),

            // ================= OFFICE SHARED (CommandBars / FileDialog) =================
            ["Office.CommandBars.Add"] = new(("Name", ObjectParamKind.OptionalString), ("Position", ObjectParamKind.OptionalInt), ("MenuBar", ObjectParamKind.OptionalBool), ("Temporary", ObjectParamKind.OptionalBool)),
            ["Office.CommandBarControls.Add"] = new(("Type", ObjectParamKind.OptionalInt), ("Id", ObjectParamKind.OptionalInt), ("Parameter", ObjectParamKind.OptionalString), ("Before", ObjectParamKind.OptionalInt), ("Temporary", ObjectParamKind.OptionalBool)),
            ["Office.FindControl"] = new(("Type", ObjectParamKind.OptionalInt), ("Id", ObjectParamKind.OptionalInt), ("Tag", ObjectParamKind.OptionalString), ("Visible", ObjectParamKind.OptionalBool), ("Recursive", ObjectParamKind.OptionalBool)),
            ["Office.FindControls"] = new(("Type", ObjectParamKind.OptionalInt), ("Id", ObjectParamKind.OptionalInt), ("Tag", ObjectParamKind.OptionalString), ("Visible", ObjectParamKind.OptionalBool)),
            ["Office.Delete"] = new(("Temporary", ObjectParamKind.OptionalBool)),
            ["Office.ShowPopup"] = new(("x", ObjectParamKind.OptionalInt), ("y", ObjectParamKind.OptionalInt)),
            ["Office.FileDialogFilters.Add"] = new(("Position", ObjectParamKind.OptionalInt))
        }
    };

    private static bool IsTargetObjectParamType(string typeName) {
        string trimmed = typeName.TrimEnd('?');
        return trimmed is "object"
            or "object[]"
            or "System.Object"
            or "System.Object[]"
            or "global::System.Object"
            or "global::System.Object[]";
    }

    private void RecordObjectParamMethod(string? typeLibName, string methodImplementation, string typeName) {
        string normalized = UnindentFourSpaces(methodImplementation).TrimEnd();
        string scope = string.IsNullOrEmpty(typeLibName) ? typeName : $"{typeLibName}.{typeName}";
        string dedupKey = $"{typeLibName ?? ""}|{normalized}";

        lock (_objectParamLogLock) {
            string? logPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "ParamMethods.txt");
            ;
            if (!string.IsNullOrWhiteSpace(logPath) &&
                !string.Equals(_initializedObjectParamLogPath, logPath, StringComparison.OrdinalIgnoreCase)) {
                _loggedObjectParamMethods.Clear();
                _orderedObjectParamMethods.Clear();

                string? directory = System.IO.Path.GetDirectoryName(logPath);
                if (!string.IsNullOrEmpty(directory))
                    System.IO.Directory.CreateDirectory(directory);

                System.IO.File.WriteAllText(
                    logPath,
                    "// Unique method implementations with object / object[] parameters (with or without modifiers)" + Environment.NewLine + Environment.NewLine,
                    Encoding.UTF8);
                _initializedObjectParamLogPath = logPath;
            }

            if (!_loggedObjectParamMethods.Add(dedupKey))
                return;

            string entry = $"// {scope}{Environment.NewLine}{normalized}";
            _orderedObjectParamMethods.Add(entry);

            if (string.IsNullOrWhiteSpace(logPath))
                return;

            System.IO.File.AppendAllText(
                logPath,
                entry + Environment.NewLine + Environment.NewLine,
                Encoding.UTF8);
        }
    }

    private enum ObjectParamKind {
        DoubleArray,
        ShortArray,
        IntArray,
        StringArray,
        StringVariantArray,
        ObjectArray,
        DoubleMatrix,
        FloatMatrix,
        OptionalString,
        OptionalBool,
        OptionalInt,
        OptionalEnum
    }

    private sealed record ObjectParamSpec(ObjectParamKind Kind, string? EnumType = null);

    private sealed record ObjectMethodTransform(
        ObjectParamKind? ReturnKind = null,
        Dictionary<string, ObjectParamSpec>? Params = null) {
        public ObjectMethodTransform(params (string Param, ObjectParamKind Kind)[] parameters)
            : this((ObjectParamKind?)null, ToDict(parameters)) { }

        public ObjectMethodTransform(ObjectParamKind returnKind, params (string Param, ObjectParamKind Kind)[] parameters)
            : this((ObjectParamKind?)returnKind, ToDict(parameters)) { }

        public ObjectMethodTransform WithEnums(params (string Param, string EnumType)[] enums) {
            var dict = Params ?? new Dictionary<string, ObjectParamSpec>(StringComparer.OrdinalIgnoreCase);
            foreach (var (param, enumType) in enums)
                dict[param] = new ObjectParamSpec(ObjectParamKind.OptionalEnum, enumType);
            return this with { Params = dict };
        }

        private static Dictionary<string, ObjectParamSpec> ToDict((string Param, ObjectParamKind Kind)[] parameters) {
            var dict = new Dictionary<string, ObjectParamSpec>(StringComparer.OrdinalIgnoreCase);
            foreach (var (param, kind) in parameters)
                dict[param] = new ObjectParamSpec(kind);
            return dict;
        }
    }

    private string? GetTransformAppKey(string? typeLibName) {
        if (typeLibName is "AutoCAD" or "AXDBLib" ||
            AdapterClassName.Equals("AutoCAD", StringComparison.OrdinalIgnoreCase) ||
            RootNamespace.Contains("AutoCAD", StringComparison.OrdinalIgnoreCase)) {
            return "AutoCAD";
        }

        static bool isOffice(string? classWord) =>
            classWord is "Office" or "Word" or "Excel" or "PowerPoint" or "Access" or "Outlook" or "ADODB" or "DAO" or "MSForms" or "VBIDE";

        if (isOffice(typeLibName) ||
            RootNamespace.Contains("Office", StringComparison.OrdinalIgnoreCase) ||
            isOffice(AdapterClassName)) {
            return "Office";
        }

        return null;
    }

    private bool TryGetObjectTransform(string? typeLibName, string typeName, string methodName, out ObjectMethodTransform transform) {
        transform = null!;
        string? appKey = GetTransformAppKey(typeLibName);
        if (appKey is null || !ObjectTransformsByApp.TryGetValue(appKey, out var methods))
            return false;

        if (!string.IsNullOrEmpty(typeLibName)) {
            if (methods.TryGetValue($"{typeLibName}.{typeName}.{methodName}", out transform!))
                return true;
            if (methods.TryGetValue($"{typeLibName}.{methodName}", out transform!))
                return true;
        }

        if (!string.IsNullOrEmpty(AdapterClassName)) {
            if (methods.TryGetValue($"{AdapterClassName}.{typeName}.{methodName}", out transform!))
                return true;
            if (methods.TryGetValue($"{AdapterClassName}.{methodName}", out transform!))
                return true;
        }

        return methods.TryGetValue($"{typeName}.{methodName}", out transform!) ||
               methods.TryGetValue(methodName, out transform!);
    }

    private bool TryGetObjectReturnTypeOverride(string? typeLibName, string typeName, string methodName, out string returnType) {
        returnType = null!;
        if (!TryGetObjectTransform(typeLibName, typeName, methodName, out var transform) || transform.ReturnKind is null)
            return false;

        returnType = transform.ReturnKind.Value switch {
            ObjectParamKind.DoubleArray => "double[]",
            ObjectParamKind.ShortArray => "short[]",
            ObjectParamKind.IntArray => "int[]",
            ObjectParamKind.StringArray => "string[]",
            ObjectParamKind.ObjectArray => "object[]",
            _ => null!
        };
        return returnType is not null;
    }

    private bool TryGetObjectParamKind(string? typeLibName, string typeName, string methodName, string paramName, out ObjectParamSpec spec) {
        spec = null!;
        return TryGetObjectTransform(typeLibName, typeName, methodName, out var transform) &&
            transform.Params is not null &&
            transform.Params.TryGetValue(paramName, out spec!);
    }
    private string GetObjectOverrideDeclType(ObjectParamSpec spec, bool isByRef) {
        if (spec.Kind == ObjectParamKind.OptionalEnum) {
            if (spec.EnumType is not null && (KnownEnums.Contains(spec.EnumType) || KnownExternalEnums.Contains(spec.EnumType))) {
                string qualified = QualifyType(spec.EnumType);
                return isByRef ? qualified : $"{qualified}?";
            }
            return "object";
        }

        if (isByRef) {
            return spec.Kind switch {
                ObjectParamKind.DoubleArray => "double[]",
                ObjectParamKind.ShortArray => "short[]",
                ObjectParamKind.IntArray => "int[]",
                ObjectParamKind.StringArray => "string[]",
                ObjectParamKind.StringVariantArray => "string[]",
                ObjectParamKind.ObjectArray => "object[]",
                ObjectParamKind.DoubleMatrix => "double[,]",
                ObjectParamKind.FloatMatrix => "float[,]",
                ObjectParamKind.OptionalString => "string",
                ObjectParamKind.OptionalBool => "bool",
                ObjectParamKind.OptionalInt => "int",
                _ => "object"
            };
        }

        return spec.Kind switch {
            ObjectParamKind.DoubleArray => "global::System.Collections.Generic.ICollection<double>",
            ObjectParamKind.ShortArray => "global::System.Collections.Generic.ICollection<short>",
            ObjectParamKind.IntArray => "global::System.Collections.Generic.ICollection<int>",
            ObjectParamKind.StringArray => "global::System.Collections.Generic.ICollection<string>",
            ObjectParamKind.StringVariantArray => "global::System.Collections.Generic.ICollection<string>",
            ObjectParamKind.ObjectArray => "global::System.Collections.Generic.IReadOnlyCollection<object>",
            ObjectParamKind.DoubleMatrix => "double[,]",
            ObjectParamKind.FloatMatrix => "float[,]",
            ObjectParamKind.OptionalString => "string",
            ObjectParamKind.OptionalBool => "bool?",
            ObjectParamKind.OptionalInt => "int?",
            _ => "object"
        };
    }

    private string BuildObjectOverridePassExpr(string pName, ObjectParamSpec spec) {
        if (spec.Kind == ObjectParamKind.OptionalEnum) {
            return spec.EnumType is not null && (KnownEnums.Contains(spec.EnumType) || KnownExternalEnums.Contains(spec.EnumType))
                ? $"({pName}.HasValue ? (object){pName}.Value : global::System.Type.Missing)"
                : pName;
        }

        return spec.Kind switch {
            ObjectParamKind.DoubleArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as double[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.ShortArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as short[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.IntArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as int[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.StringArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as string[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.StringVariantArray => $"({pName} is null ? (object)global::System.Type.Missing : new ComVariantArray(global::System.Linq.Enumerable.ToArray<object>({pName})))",
            ObjectParamKind.ObjectArray => $"({pName} is null ? (object)global::System.Type.Missing : new ComVariantArray(global::System.Linq.Enumerable.ToArray<object>({pName})))",
            ObjectParamKind.DoubleMatrix => $"((object){pName} ?? global::System.Type.Missing)",
            ObjectParamKind.FloatMatrix => $"((object){pName} ?? global::System.Type.Missing)",
            ObjectParamKind.OptionalString => $"((object){pName} ?? global::System.Type.Missing)",
            ObjectParamKind.OptionalBool => $"({pName}.HasValue ? (object){pName}.Value : global::System.Type.Missing)",
            ObjectParamKind.OptionalInt => $"({pName}.HasValue ? (object){pName}.Value : global::System.Type.Missing)",
            _ => pName
        };
    }

    private string BuildObjectOverrideAssignBack(string pName, ObjectParamSpec spec, string argsLocal, int index, string fnComName) {
        if (spec.Kind == ObjectParamKind.OptionalEnum) {
            return spec.EnumType is not null && (KnownEnums.Contains(spec.EnumType) || KnownExternalEnums.Contains(spec.EnumType))
                ? $"{pName} = UnwrapOutValue<{QualifyType(spec.EnumType)}>({argsLocal}[{index}], \"{fnComName}\");"
                : $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]);";
        }

        return spec.Kind switch {
            ObjectParamKind.DoubleArray => $"{pName} = UnwrapOutArray<double>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.ShortArray => $"{pName} = UnwrapOutArray<short>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.IntArray => $"{pName} = UnwrapOutArray<int>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.StringArray => $"{pName} = UnwrapOutArray<string>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.StringVariantArray => $"{pName} = UnwrapOutArray<string>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.ObjectArray => $"{pName} = UnwrapOutArray<object>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.DoubleMatrix => $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]) as double[,];",
            ObjectParamKind.FloatMatrix => $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]) as float[,];",
            ObjectParamKind.OptionalString => $"{pName} = UnwrapOutString({argsLocal}[{index}]);",
            ObjectParamKind.OptionalBool => $"{pName} = UnwrapOutValue<bool>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.OptionalInt => $"{pName} = UnwrapOutValue<int>({argsLocal}[{index}], \"{fnComName}\");",
            _ => $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]);"
        };
    }
}