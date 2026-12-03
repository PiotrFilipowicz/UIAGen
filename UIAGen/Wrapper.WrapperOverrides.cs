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
using System.IO;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Xml.Linq;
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
            ["AppendOuterLoop"] = new(("ObjectArray", ObjectParamKind.DispatchArray)),
            ["AppendInnerLoop"] = new(("ObjectArray", ObjectParamKind.DispatchArray)),
            ["InsertLoopAt"] = new(("ObjectArray", ObjectParamKind.DispatchArray)),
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
                ("TemplateName", ObjectParamKind.OptionalString)),
            //With return type overrides for methods that return object or object[] to specify the expected return type
            ["ArrayRectangular"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["Explode"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["Offset"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["SelectionSet"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["RotateSelectionSet"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["GetAttributes"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["GetConstantAttributes"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["GetDynamicBlockProperties"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),

            ["GetControlPoint"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.DoubleArray),
            ["GetFitPoint"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.DoubleArray),
            ["GetLeaderLineVertices"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.DoubleArray),
            ["GetDoglegDirection"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.DoubleArray),
            ["GetAttachmentPoint"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.DoubleArray),
            ["GetCellExtents"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.DoubleArray),

            ["GetCanonicalMediaNames"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.StringArray),
            ["GetPlotDeviceNames"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.StringArray),
            ["GetPlotStyleTableNames"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.StringArray),
            ["ListArx"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.StringArray),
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
            ["Word.Document.GetCrossReferenceItems"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.StringArray),
            ["Word.RemoveNumbers"] = new ObjectMethodTransform().WithEnums(("NumberType", "WdNumberType")),
            ["Word.ConvertNumbersToText"] = new ObjectMethodTransform().WithEnums(("NumberType", "WdNumberType")),
            ["Word.CountNumberedItems"] = new ObjectMethodTransform(("Level", ObjectParamKind.OptionalInt)).WithEnums(("NumberType", "WdNumberType")),
            ["Word.Selection.InsertCells"] = new ObjectMethodTransform().WithEnums(("ShiftCells", "WdInsertCells")),
            ["Word.Chart.Axes"] = new ObjectMethodTransform().WithEnums(("Type", "XlAxisType")),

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
            ["Excel.WorksheetFunction.EncodeURL"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.OptionalString),
            ["Excel.WorksheetFunction.WebService"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.OptionalString),
            ["Excel.Validation.Add"] = new ObjectMethodTransform().WithEnums(("AlertStyle", "XlDVAlertStyle"), ("Operator", "XlFormatConditionOperator")),
            ["Excel.Validation.Modify"] = new ObjectMethodTransform().WithEnums(("Type", "XlDVType"), ("AlertStyle", "XlDVAlertStyle"), ("Operator", "XlFormatConditionOperator")),
            ["Excel.FormatConditions.Add"] = new ObjectMethodTransform().WithEnums(("Operator", "XlFormatConditionOperator")),
            ["Excel.FormatCondition.Modify"] = new ObjectMethodTransform().WithEnums(("Operator", "XlFormatConditionOperator")),
            ["Excel.SortFields.Add"] = new ObjectMethodTransform().WithEnums(("SortOn", "XlSortOn"), ("Order", "XlSortOrder"), ("DataOption", "XlSortDataOption")),
            ["Excel.SortFields.Add2"] = new ObjectMethodTransform().WithEnums(("SortOn", "XlSortOn"), ("Order", "XlSortOrder"), ("DataOption", "XlSortDataOption")),
            ["Excel.Shape.CopyPicture"] = new ObjectMethodTransform().WithEnums(("Appearance", "XlPictureAppearance"), ("Format", "XlCopyPictureFormat")),
            ["Excel.Chart.Axes"] = new ObjectMethodTransform().WithEnums(("Type", "XlAxisType")),
            ["Excel.Shapes.AddChart"] = new ObjectMethodTransform().WithEnums(("XlChartType", "XlChartType")),
            ["Excel.Shapes.AddChart2"] = new ObjectMethodTransform(("Style", ObjectParamKind.OptionalInt), ("NewLayout", ObjectParamKind.OptionalBool)).WithEnums(("XlChartType", "XlChartType")),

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
            ["Outlook.Row.GetValues"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.ObjectArray),
            ["Outlook.Attachments.Add"] = new ObjectMethodTransform(("Position", ObjectParamKind.OptionalInt), ("DisplayName", ObjectParamKind.OptionalString)).WithEnums(("Type", "OlAttachmentType")),
            ["Outlook.Categories.Add"] = new ObjectMethodTransform().WithEnums(("Color", "OlCategoryColor"), ("ShortcutKey", "OlCategoryShortcutKey")),
            ["Outlook.MAPIFolder.GetExplorer"] = new ObjectMethodTransform().WithEnums(("DisplayMode", "OlFolderDisplayMode")),
            ["Outlook.Folders.Add"] = new ObjectMethodTransform().WithEnums(("Type", "OlDefaultFolders")),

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
            ["Access.Application.StringFromGUID"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.OptionalString),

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
            ["DAO.DBEngine.Idle"] = new ObjectMethodTransform().WithEnums(("Action", "IdleEnum")),
            // ================= OFFICE SHARED (CommandBars / FileDialog) =================
            ["Office.CommandBars.Add"] = new(("Name", ObjectParamKind.OptionalString), ("Position", ObjectParamKind.OptionalInt), ("MenuBar", ObjectParamKind.OptionalBool), ("Temporary", ObjectParamKind.OptionalBool)),
            ["Office.CommandBarControls.Add"] = new(("Type", ObjectParamKind.OptionalInt), ("Id", ObjectParamKind.OptionalInt), ("Parameter", ObjectParamKind.OptionalString), ("Before", ObjectParamKind.OptionalInt), ("Temporary", ObjectParamKind.OptionalBool)),
            ["Office.FindControl"] = new(("Type", ObjectParamKind.OptionalInt), ("Id", ObjectParamKind.OptionalInt), ("Tag", ObjectParamKind.OptionalString), ("Visible", ObjectParamKind.OptionalBool), ("Recursive", ObjectParamKind.OptionalBool)),
            ["Office.FindControls"] = new(("Type", ObjectParamKind.OptionalInt), ("Id", ObjectParamKind.OptionalInt), ("Tag", ObjectParamKind.OptionalString), ("Visible", ObjectParamKind.OptionalBool)),
            ["Office.Delete"] = new(("Temporary", ObjectParamKind.OptionalBool)),
            ["Office.ShowPopup"] = new(("x", ObjectParamKind.OptionalInt), ("y", ObjectParamKind.OptionalInt)),
            ["Office.FileDialogFilters.Add"] = new(("Position", ObjectParamKind.OptionalInt)),
            ["Office.DocumentProperties.Add"] = new ObjectMethodTransform().WithEnums(("Type", "MsoDocProperties")),
        },

        ["Adobe"] = new(StringComparer.OrdinalIgnoreCase) {
            // ================= ILLUSTRATOR =================
            ["Illustrator.Application.DoScript"] = new(("Dialogs", ObjectParamKind.OptionalBool)),
            ["Illustrator.Application.Open"] = new ObjectMethodTransform().WithEnums(("DocumentColorSpace", "AiDocumentColorSpace")),
            ["Illustrator.DoJavaScript"] = new ObjectMethodTransform(("Arguments", ObjectParamKind.ObjectArray)).WithEnums(("ExecutionMode", "AiJavaScriptExecutionMode")),
            ["Illustrator.DoJavaScriptFile"] = new ObjectMethodTransform(("Arguments", ObjectParamKind.ObjectArray)).WithEnums(("ExecutionMode", "AiJavaScriptExecutionMode")),
            ["Illustrator.ConvertSampleColor"] = new(
        ObjectParamKind.DoubleArray,
        ("SourceColor", ObjectParamKind.DoubleArray),
        ("SourceHasAlpha", ObjectParamKind.OptionalBool),
        ("DestHasAlpha", ObjectParamKind.OptionalBool)),
            ["Illustrator.OffsetPath"] = new ObjectMethodTransform().WithEnums(("LineJoin", "AiStrokeJoin")),

            ["Illustrator.Document.Close"] = new ObjectMethodTransform().WithEnums(("Saving", "AiSaveOptions")),
            ["Illustrator.ExportForScreens"] = new(("FileNamePrefix", ObjectParamKind.OptionalString)),
            ["Illustrator.ImportFileIntoDocument"] = new(
        ("LibraryName", ObjectParamKind.OptionalString),
        ("ItemName", ObjectParamKind.OptionalString),
        ("ElementRef", ObjectParamKind.OptionalString),
        ("AdobeStockId", ObjectParamKind.OptionalString),
        ("AdobeStockLicense", ObjectParamKind.OptionalString),
        ("ShouldLoadToPlaceGun", ObjectParamKind.OptionalBool)),
            ["Illustrator.ImportPDFPreset"] = new(("ReplacingPreset", ObjectParamKind.OptionalBool)),
            ["Illustrator.ImportPerspectiveGridPreset"] = new(("PerspectivePreset", ObjectParamKind.OptionalString)),
            ["Illustrator.ImageCapture"] = new(("ClipBounds", ObjectParamKind.DoubleArray)),
            ["Illustrator.WindowCapture"] = new(("WindowSize", ObjectParamKind.DoubleArray)),
            ["Illustrator.Rasterize"] = new(("ClipBounds", ObjectParamKind.DoubleArray)),
            ["Illustrator.RearrangeArtboards"] = new ObjectMethodTransform(
        ("ArtboardRowsOrCols", ObjectParamKind.OptionalInt),
        ("ArtboardMoveArtwork", ObjectParamKind.OptionalBool)).WithEnums(("ArtboardLayout", "AiDocumentArtboardLayout")),
            ["Illustrator.FitArtboardToSelectedArt"] = new(("Index", ObjectParamKind.OptionalInt)),
            ["Illustrator.ConvertCoordinate"] = new(
        ObjectParamKind.DoubleArray,
        ("Coordinate", ObjectParamKind.DoubleArray)),

            ["Illustrator.Translate"] = new(
        ("TransformObjects", ObjectParamKind.OptionalBool),
        ("TransformFillPatterns", ObjectParamKind.OptionalBool),
        ("TransformFillGradients", ObjectParamKind.OptionalBool),
        ("TransformStrokePattern", ObjectParamKind.OptionalBool)),
            ["Illustrator.Resize"] = new ObjectMethodTransform(
        ("ChangePositions", ObjectParamKind.OptionalBool),
        ("ChangeFillPatterns", ObjectParamKind.OptionalBool),
        ("ChangeFillGradients", ObjectParamKind.OptionalBool),
        ("ChangeStrokePattern", ObjectParamKind.OptionalBool),
        ("ChangeLineWidths", ObjectParamKind.OptionalBool))
        .WithEnums(("ScaleAbout", "AiTransformation")),
            ["Illustrator.Rotate"] = new ObjectMethodTransform(
        ("ChangePositions", ObjectParamKind.OptionalBool),
        ("ChangeFillPatterns", ObjectParamKind.OptionalBool),
        ("ChangeFillGradients", ObjectParamKind.OptionalBool),
        ("ChangeStrokePattern", ObjectParamKind.OptionalBool))
        .WithEnums(("RotateAbout", "AiTransformation")),
            ["Illustrator.Transform"] = new ObjectMethodTransform(
        ("ChangePositions", ObjectParamKind.OptionalBool),
        ("ChangeFillPatterns", ObjectParamKind.OptionalBool),
        ("ChangeFillGradients", ObjectParamKind.OptionalBool),
        ("ChangeStrokePattern", ObjectParamKind.OptionalBool),
        ("ChangeLineWidths", ObjectParamKind.OptionalBool)).WithEnums(("TransformAbout", "AiTransformation")),
            ["Illustrator.Duplicate"] = new ObjectMethodTransform().WithEnums(("InsertionLocation", "AiElementPlacement")),

            ["Illustrator.PathItems.Ellipse"] = new(("Reversed", ObjectParamKind.OptionalBool), ("Inscribed", ObjectParamKind.OptionalBool)),
            ["Illustrator.PathItems.Rectangle"] = new(("Reversed", ObjectParamKind.OptionalBool)),
            ["Illustrator.PathItems.RoundedRectangle"] = new(("Reversed", ObjectParamKind.OptionalBool)),
            ["Illustrator.PathItems.Polygon"] = new(("Sides", ObjectParamKind.OptionalInt), ("Reversed", ObjectParamKind.OptionalBool)),
            ["Illustrator.PathItems.Star"] = new(("Points", ObjectParamKind.OptionalInt), ("Reversed", ObjectParamKind.OptionalBool)),
            ["Illustrator.SetEntirePath"] = new(("PathPoints", ObjectParamKind.ObjectArray)),
            ["Illustrator.TracingObject.ExpandTracing"] = new(("Viewed", ObjectParamKind.OptionalBool)),

            ["Illustrator.PointText"] = new ObjectMethodTransform(("Anchor", ObjectParamKind.DoubleArray)).WithEnums(("Orientation", "AiTextOrientation")),
            ["Illustrator.AreaText"] = new ObjectMethodTransform(("PostFix", ObjectParamKind.OptionalBool)).WithEnums(("Orientation", "AiTextOrientation")),
            ["Illustrator.PathText"] = new ObjectMethodTransform(("PostFix", ObjectParamKind.OptionalBool)).WithEnums(("Orientation", "AiTextOrientation")),
            ["Illustrator.TextRange.Select"] = new(("AddToDocument", ObjectParamKind.OptionalBool)),
            ["Illustrator.Characters.Add"] = new ObjectMethodTransform().WithEnums(("InsertionLocation", "AiElementPlacement")),
            ["Illustrator.Words.Add"] = new ObjectMethodTransform().WithEnums(("InsertionLocation", "AiElementPlacement")),
            ["Illustrator.Paragraphs.Add"] = new ObjectMethodTransform().WithEnums(("InsertionLocation", "AiElementPlacement")),
            ["Illustrator.CharacterStyle.ApplyTo"] = new(("ClearingOverrides", ObjectParamKind.OptionalBool)),
            ["Illustrator.ParagraphStyle.ApplyTo"] = new(("ClearingOverrides", ObjectParamKind.OptionalBool)),

            ["Illustrator.Artboards.Insert"] = new(("ArtboardRect", ObjectParamKind.DoubleArray)),
            ["Illustrator.Artboards.Add"] = new(("ArtboardRect", ObjectParamKind.DoubleArray)),
            ["Illustrator.Swatches.GetSelected"] = new ObjectMethodTransform(("IncludeSwatchInGroup", ObjectParamKind.OptionalBool)).WithReturnArray("Swatch"),
            ["Illustrator.SwatchGroup.GetAllSwatches"] = new ObjectMethodTransform().WithReturnArray("Swatch"),
            ["Illustrator.Spot.GetInternalColor"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.DoubleArray),
            ["Illustrator.Symbols.Add"] = new ObjectMethodTransform().WithEnums(("RegistrationPoint", "AiSymbolRegistrationPoint")),
            ["Illustrator.Symbols.AddWith9SliceScaling"] = new ObjectMethodTransform().WithEnums(("RegistrationPoint", "AiSymbolRegistrationPoint")),
            ["Illustrator.Brushes.Add"] = new(("BrushName", ObjectParamKind.OptionalString)),
            ["Illustrator.Documents.AddDocument"] = new(("ShowOptionsDialog", ObjectParamKind.OptionalBool)),
            ["Illustrator.Documents.AddDocumentWithDialogOption"] = new(("ShowOptionsDialog", ObjectParamKind.OptionalBool)),
            ["Illustrator.Documents.Add"] = new ObjectMethodTransform(
        ("NumArtboards", ObjectParamKind.OptionalInt),
        ("ArtboardRowsOrCols", ObjectParamKind.OptionalInt)).WithEnums(
            ("DocumentColorSpace", "AiDocumentColorSpace"),
            ("ArtboardLayout", "AiDocumentArtboardLayout")),

            // ================= PHOTOSHOP =================
            ["Photoshop.Application.Open"] = new(("AsSmartObject", ObjectParamKind.OptionalBool)),
            ["Photoshop.DoJavaScript"] = new ObjectMethodTransform(("Arguments", ObjectParamKind.ObjectArray)).WithEnums(("ExecutionMode", "PsJavaScriptExecutionMode")),
            ["Photoshop.DoJavaScriptFile"] = new ObjectMethodTransform(("Arguments", ObjectParamKind.ObjectArray)).WithEnums(("ExecutionMode", "PsJavaScriptExecutionMode")),
            ["Photoshop.MakePDFPresentation"] = new(("InputFiles", ObjectParamKind.StringArray)),
            ["Photoshop.MakePhotomerge"] = new(("InputFiles", ObjectParamKind.StringArray)),
            ["Photoshop.MakeContactSheet"] = new(("InputFiles", ObjectParamKind.StringArray)),
            ["Photoshop.MakePicturePackage"] = new(("InputFiles", ObjectParamKind.StringArray)),
            ["Photoshop.Batch"] = new(("InputFiles", ObjectParamKind.StringArray)),
            ["Photoshop.ExecuteAction"] = new ObjectMethodTransform().WithEnums(("DisplayDialogs", "PsDialogModes")),
            ["Photoshop.ChangeColorSettings"] = new(("Name", ObjectParamKind.OptionalString), ("File", ObjectParamKind.OptionalString)),

            ["Photoshop.Document.Close"] = new ObjectMethodTransform().WithEnums(("Saving", "PsSaveOptions")),
            ["Photoshop.Document.SplitChannels"] = new ObjectMethodTransform().WithReturnArray("Document"),
            ["Photoshop.ConvertProfile"] = new(("BlackPointCompensation", ObjectParamKind.OptionalBool), ("Dither", ObjectParamKind.OptionalBool)),
            ["Photoshop.Crop"] = new(("Bounds", ObjectParamKind.DoubleArray)),
            ["Photoshop.Document.Export"] = new ObjectMethodTransform().WithEnums(("ExportAs", "PsExportType")),
            ["Photoshop.Paste"] = new(("IntoSelection", ObjectParamKind.OptionalBool)),
            ["Photoshop.PrintOut"] = new ObjectMethodTransform(
        ("PrintSpace", ObjectParamKind.OptionalString),
        ("BlackPointCompensation", ObjectParamKind.OptionalBool)).WithEnums(
            ("SourceSpace", "PsSourceSpaceType"),
            ("Intent", "PsIntent")),
            ["Photoshop.RecordMeasurements"] = new ObjectMethodTransform(("DataPoints", ObjectParamKind.StringArray)).WithEnums(("Source", "PsMeasurementSource")),
            ["Photoshop.ResizeCanvas"] = new ObjectMethodTransform().WithEnums(("Anchor", "PsAnchorPosition")),
            ["Photoshop.ResizeImage"] = new ObjectMethodTransform().WithEnums(("ResampleMethod", "PsResampleMethod")),
            ["Photoshop.SaveAs"] = new ObjectMethodTransform(("AsCopy", ObjectParamKind.OptionalBool)).WithEnums(("ExtensionType", "PsExtensionType")),
            ["Photoshop.Trim"] = new ObjectMethodTransform(
        ("Top", ObjectParamKind.OptionalBool),
        ("Left", ObjectParamKind.OptionalBool),
        ("Bottom", ObjectParamKind.OptionalBool),
        ("Right", ObjectParamKind.OptionalBool)).WithEnums(("Type", "PsTrimType")),

            ["Photoshop.Copy"] = new(("Merge", ObjectParamKind.OptionalBool)),
            ["Photoshop.ApplyLensBlur"] = new ObjectMethodTransform(
        ("FocalDistance", ObjectParamKind.OptionalInt),
        ("InvertDepthMap", ObjectParamKind.OptionalBool),
        ("Radius", ObjectParamKind.OptionalInt),
        ("BladeCurvature", ObjectParamKind.OptionalInt),
        ("Rotation", ObjectParamKind.OptionalInt),
        ("Brightness", ObjectParamKind.OptionalInt),
        ("Threshold", ObjectParamKind.OptionalInt),
        ("Amount", ObjectParamKind.OptionalInt),
        ("Monochromatic", ObjectParamKind.OptionalBool))
        .WithEnums(
            ("Source", "PsDepthMapSource"),
            ("Shape", "PsGeometry"),
            ("Distribution", "PsNoiseDistribution")),
            ["Photoshop.ApplyRadialBlur"] = new(("BlurCenter", ObjectParamKind.DoubleArray)),
            ["Photoshop.ApplyGlassEffect"] = new ObjectMethodTransform(
        ("Invert", ObjectParamKind.OptionalBool),
        ("TextureFile", ObjectParamKind.OptionalString))
        .WithEnums(("Texture", "PsTextureType")),
            ["Photoshop.ApplyShear"] = new(("Curve", ObjectParamKind.ObjectArray)),
            ["Photoshop.ApplyLensFlare"] = new(("FlareCenter", ObjectParamKind.DoubleArray)),
            ["Photoshop.ApplyCustomFilter"] = new(("Characteristics", ObjectParamKind.IntArray)),
            ["Photoshop.AdjustCurves"] = new(("CurveShape", ObjectParamKind.ObjectArray)),
            ["Photoshop.AdjustColorBalance"] = new(
        ("Shadows", ObjectParamKind.IntArray),
        ("Midtones", ObjectParamKind.IntArray),
        ("Highlights", ObjectParamKind.IntArray),
        ("PreserveLuminosity", ObjectParamKind.OptionalBool)),
            ["Photoshop.SelectiveColor"] = new(
        ("Reds", ObjectParamKind.DoubleArray),
        ("Yellows", ObjectParamKind.DoubleArray),
        ("Greens", ObjectParamKind.DoubleArray),
        ("Cyans", ObjectParamKind.DoubleArray),
        ("Blues", ObjectParamKind.DoubleArray),
        ("Magentas", ObjectParamKind.DoubleArray),
        ("Whites", ObjectParamKind.DoubleArray),
        ("Neutrals", ObjectParamKind.DoubleArray),
        ("Blacks", ObjectParamKind.DoubleArray)),
            ["Photoshop.MixChannels"] = new(("OutputChannels", ObjectParamKind.ObjectArray), ("Monochrome", ObjectParamKind.OptionalBool)),
            ["Photoshop.PhotoFilter"] = new(("Density", ObjectParamKind.OptionalInt), ("PreserveLuminosity", ObjectParamKind.OptionalBool)),
            ["Photoshop.ShadowHighlight"] = new(
        ("ShadowAmount", ObjectParamKind.OptionalInt),
        ("ShadowWidth", ObjectParamKind.OptionalInt),
        ("ShadowRaduis", ObjectParamKind.OptionalInt),
        ("HighlightAmount", ObjectParamKind.OptionalInt),
        ("HighlightWidth", ObjectParamKind.OptionalInt),
        ("HighlightRaduis", ObjectParamKind.OptionalInt),
        ("ColorCorrection", ObjectParamKind.OptionalInt),
        ("MidtoneContrast", ObjectParamKind.OptionalInt)),
            ["Photoshop.Rotate"] = new ObjectMethodTransform().WithEnums(("Anchor", "PsAnchorPosition")),
            ["Photoshop.Resize"] = new ObjectMethodTransform().WithEnums(("Anchor", "PsAnchorPosition")),
            ["Photoshop.Duplicate"] = new ObjectMethodTransform(
        ("Name", ObjectParamKind.OptionalString),
        ("MergeLayersOnly", ObjectParamKind.OptionalBool))
        .WithEnums(("InsertionLocation", "PsElementPlacement")),

            ["Photoshop.Selection.Fill"] = new ObjectMethodTransform(
        ("Opacity", ObjectParamKind.OptionalInt),
        ("PreserveTransparency", ObjectParamKind.OptionalBool)).WithEnums(("Mode", "PsColorBlendMode")),
            ["Photoshop.Selection.Stroke"] = new ObjectMethodTransform(
        ("Opacity", ObjectParamKind.OptionalInt),
        ("PreserveTransparency", ObjectParamKind.OptionalBool))
        .WithEnums(
            ("Location", "PsStrokeLocation"),
            ("Mode", "PsColorBlendMode")),
            ["Photoshop.Selection.Select"] = new ObjectMethodTransform(
        ("Region", ObjectParamKind.ObjectArray),
        ("AntiAlias", ObjectParamKind.OptionalBool))
        .WithEnums(("Type", "PsSelectionType")),
            ["Photoshop.Selection.Store"] = new ObjectMethodTransform().WithEnums(("Combination", "PsSelectionType")),
            ["Photoshop.Selection.Load"] = new ObjectMethodTransform(("Inverting", ObjectParamKind.OptionalBool))
        .WithEnums(("Combination", "PsSelectionType")),
            ["Photoshop.Selection.RotateBoundary"] = new ObjectMethodTransform().WithEnums(("Anchor", "PsAnchorPosition")),
            ["Photoshop.Selection.ResizeBoundary"] = new ObjectMethodTransform().WithEnums(("Anchor", "PsAnchorPosition")),
            ["Photoshop.LayerComps.Add"] = new(
        ("Comment", ObjectParamKind.OptionalString),
        ("Appearance", ObjectParamKind.OptionalBool),
        ("Position", ObjectParamKind.OptionalBool),
        ("Visibility", ObjectParamKind.OptionalBool),
        ("ChildLayerCompState", ObjectParamKind.OptionalBool)),
            ["Photoshop.PathItems.Add"] = new(("EntirePath", ObjectParamKind.ObjectArray)),
            ["Photoshop.PathItem.MakeSelection"] = new ObjectMethodTransform(("AntiAlias", ObjectParamKind.OptionalBool))
        .WithEnums(("Operation", "PsSelectionType")),
            ["Photoshop.PathItem.FillPath"] = new ObjectMethodTransform(
        ("Opacity", ObjectParamKind.OptionalInt),
        ("PreserveTransparency", ObjectParamKind.OptionalBool),
        ("AntiAlias", ObjectParamKind.OptionalBool),
        ("WholePath", ObjectParamKind.OptionalBool))
        .WithEnums(("Mode", "PsColorBlendMode")),
            ["Photoshop.PathItem.StrokePath"] = new ObjectMethodTransform(("SimulatePressure", ObjectParamKind.OptionalBool))
        .WithEnums(("Tool", "PsToolType")),
            ["Photoshop.CountItems.Add"] = new(("Position", ObjectParamKind.DoubleArray)),
            ["Photoshop.ColorSamplers.Add"] = new(("Position", ObjectParamKind.DoubleArray)),
            ["Photoshop.ColorSampler.Move"] = new(("Position", ObjectParamKind.DoubleArray)),
            ["Photoshop.Documents.Add"] = new ObjectMethodTransform(
        ("Name", ObjectParamKind.OptionalString),
        ("ColorProfileName", ObjectParamKind.OptionalString))
        .WithEnums(
            ("Mode", "PsNewDocumentMode"),
            ("InitialFill", "PsDocumentFill"),
            ("BitsPerChannel", "PsBitsPerChannelType")),
            ["Photoshop.Notifiers.Add"] = new(("EventClass", ObjectParamKind.OptionalString)),
            ["Photoshop.MeasurementLog.ExportMeasurements"] = new ObjectMethodTransform(("DataPoints", ObjectParamKind.StringArray))
        .WithEnums(("Range", "PsMeasurementRange")),
            ["Photoshop.MeasurementLog.DeleteMeasurements"] = new ObjectMethodTransform().WithEnums(("Range", "PsMeasurementRange")),

            // ================= INDESIGN =================
            ["InDesign.ApplyGrammarFix"] = new(("SuggestionIndex", ObjectParamKind.OptionalInt)),
            ["InDesign.ConvertToTable"] = new(("ColumnSeparator", ObjectParamKind.OptionalString), ("RowSeparator", ObjectParamKind.OptionalString)),
            ["InDesign.Text.CreateOutlines"] = new ObjectMethodTransform().WithReturnObjects("PageItem"),
            ["InDesign.TextFrame.ReleaseCompoundPath"] = new ObjectMethodTransform().WithReturnObjects("PageItem"),
            ["InDesign.TransformValuesOf"] = new ObjectMethodTransform().WithReturnObjects("TransformationMatrix"),
            ["InDesign.Cell.Unmerge"] = new ObjectMethodTransform().WithReturnObjects("Cell"),
            ["InDesign.XMLElement.Validate"] = new ObjectMethodTransform().WithReturnObjects("ValidationError"),
            ["InDesign.TextVariable.ConvertToText"] = new ObjectMethodTransform().WithReturnObjects("Text"),
            ["InDesign.FindText"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.ChangeText"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.FindGrep"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.ChangeGrep"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.FindGlyph"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.ChangeGlyph"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.FindTransliterate"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.ChangeTransliterate"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InDesign.FindObject"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("PageItem"),
            ["InDesign.ChangeObject"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("PageItem"),
            ["InDesign.FindHyperlinks"] = new ObjectMethodTransform().WithEnums(("SortOrder", "idRangeSortOrder")).WithReturnObjects("Hyperlink"),
            ["InDesign.CreatePlainTextQRCode"] = new(("PlainText", ObjectParamKind.OptionalString)),
            ["InDesign.CreateHyperlinkQRCode"] = new(("UrlLink", ObjectParamKind.OptionalString)),
            ["InDesign.CreateTextMsgQRCode"] = new(("CellNumber", ObjectParamKind.OptionalString), ("TextMessage", ObjectParamKind.OptionalString)),
            ["InDesign.CreateEmailQRCode"] = new(("EmailAddress", ObjectParamKind.OptionalString), ("Subject", ObjectParamKind.OptionalString), ("Body", ObjectParamKind.OptionalString)),
            ["InDesign.CreateVCardQRCode"] = new(
        ("FirstName", ObjectParamKind.OptionalString),
        ("LastName", ObjectParamKind.OptionalString),
        ("JobTitle", ObjectParamKind.OptionalString),
        ("CellPhone", ObjectParamKind.OptionalString),
        ("Phone", ObjectParamKind.OptionalString),
        ("Email", ObjectParamKind.OptionalString),
        ("Organisation", ObjectParamKind.OptionalString),
        ("StreetAddress", ObjectParamKind.OptionalString),
        ("City", ObjectParamKind.OptionalString),
        ("AdrState", ObjectParamKind.OptionalString),
        ("Country", ObjectParamKind.OptionalString),
        ("PostalCode", ObjectParamKind.OptionalString),
        ("Website", ObjectParamKind.OptionalString)),
            ["InDesign.CreateTextFragmentLink"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InDesign.ConvertShape"] = new(("NumberOfSides", ObjectParamKind.OptionalInt)),
            ["InDesign.Transform"] = new(("ReplacingCurrent", ObjectParamKind.OptionalBool)),
            ["InDesign.RedefineScaling"] = new(("To", ObjectParamKind.DoubleArray)),
            ["InDesign.Resize"] = new(("Values", ObjectParamKind.DoubleArray)),
            ["InDesign.Reframe"] = new(("OpposingCorners", ObjectParamKind.ObjectArray)),
            ["InDesign.Duplicate"] = new(("By", ObjectParamKind.DoubleArray), ("Name", ObjectParamKind.OptionalString)),
            ["InDesign.Move"] = new(("By", ObjectParamKind.DoubleArray)),
            ["InDesign.PlaceXML"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.PlaceAndLink"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.Place"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.ContentPlace"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.Documents.Add"] = new ObjectMethodTransform(("ShowingWindow", ObjectParamKind.OptionalBool))
                .WithWrappers(("DocumentPreset", "DocumentPreset")),
            ["InDesign.Polygons.Add"] = new(("NumberOfSides", ObjectParamKind.OptionalInt)),
            ["InDesign.MixedInks.Add"] = new(("InkList", ObjectParamKind.ObjectArray), ("InkPercentages", ObjectParamKind.DoubleArray)),
            ["InDesign.MixedInkGroups.Add"] = new(("InkPercentages", ObjectParamKind.DoubleArray), ("RepeatValues", ObjectParamKind.DoubleArray), ("IncrementValues", ObjectParamKind.DoubleArray)),
            ["InDesign.TransformationMatrix.ChangeCoordinates"] = new(ObjectParamKind.DoubleArray, ("Point", ObjectParamKind.DoubleArray)),
            ["InDesign.TransformationMatrices.Add"] = new(("MatrixValues", ObjectParamKind.DoubleArray)),
            ["InDesign.AddException"] = new(("AddedExceptions", ObjectParamKind.StringArray)),
            ["InDesign.RemoveException"] = new(("RemovedExceptions", ObjectParamKind.StringArray)),
            ["InDesign.AddWord"] = new(("AddedWords", ObjectParamKind.StringArray)),
            ["InDesign.RemoveWord"] = new(("RemovedWords", ObjectParamKind.StringArray)),
            ["InDesign.MathObjects.Add"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.FlexObjects.Add"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.Relink"] = new(("To", ObjectParamKind.OptionalString)),
            ["InDesign.Unembed"] = new(("To", ObjectParamKind.OptionalString)),
            ["InDesign.RelinkTextFragmentLink"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InDesign.ConvertToText"] = new(("ColumnSeparator", ObjectParamKind.OptionalString), ("RowSeparator", ObjectParamKind.OptionalString)),
            ["InDesign.PlaceIntoInlineFrame"] = new(("Dimensions", ObjectParamKind.DoubleArray)),
            ["InDesign.SetContent"] = new(("RelativeBasePath", ObjectParamKind.OptionalString)),
            ["InDesign.PlaceIntoFrame"] = new(("GeometricBounds", ObjectParamKind.DoubleArray)),
            ["InDesign.PlaceIntoCopy"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.EvaluateXPathExpression"] = new ObjectMethodTransform(("PrefixMappingTable", ObjectParamKind.ObjectArray)).WithReturnObjects("XMLItem"),
            ["InDesign.XMLTags.Add"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InDesign.XMLRuleProcessors.Add"] = new(("RulePaths", ObjectParamKind.ObjectArray), ("PrefixMappingTable", ObjectParamKind.ObjectArray)),
            ["InDesign.InsertAnchoredObject"] = new ObjectMethodTransform().WithEnums(("AnchoredPosition", "idAnchorPosition")),
            ["InDesign.ScriptMenuActions.Add"] = new(("Title", ObjectParamKind.OptionalString)),
            ["InDesign.CrossReferenceFormats.Add"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InDesign.BuildingBlocks.Add"] = new(("CustomText", ObjectParamKind.OptionalString)),
            ["InDesign.Index.Generate"] = new ObjectMethodTransform(("PlacePoint", ObjectParamKind.DoubleArray)).WithReturnObjects("Story"),
            ["InDesign.Topics.Add"] = new(("SortBy", ObjectParamKind.OptionalString)),
            ["InDesign.CrossReferences.Add"] = new(("CustomTypeString", ObjectParamKind.OptionalString)),
            ["InDesign.Application.DumpFromMemoryMark"] = new(("From", ObjectParamKind.OptionalInt)),
            ["InDesign.Application.DumpBetweenMemoryMarks"] = new(("From", ObjectParamKind.OptionalInt), ("To", ObjectParamKind.OptionalInt)),
            ["InDesign.Application.CreateCollection"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["InDesign.Application.ExportFolioToPackage"] = new(("MiniFolioList", ObjectParamKind.ObjectArray)),
            ["InDesign.Application.ExportFolioToDirectory"] = new(("MiniFolioList", ObjectParamKind.ObjectArray)),
            ["InDesign.Application.ExportFolioToDirectoryPackage"] = new(("MiniFolioList", ObjectParamKind.ObjectArray)),
            ["InDesign.Application.ApplyShortcutSet"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InDesign.Application.ApplyWorkspace"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InDesign.Application.ApplyMenuCustomization"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InDesign.Application.DoScript"] = new(("WithArguments", ObjectParamKind.ObjectArray)),
            ["InDesign.Application.GenerateIDMLSchema"] = new(("PackageFormat", ObjectParamKind.OptionalBool)),
            ["InDesign.Application.FindKeyStrings"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.StringArray),
            ["InDesign.PrintOut"] = new(("PrintDialog", ObjectParamKind.OptionalBool)),
            ["InDesign.ColorTransform"] = new(ObjectParamKind.DoubleArray, ("ColorValue", ObjectParamKind.DoubleArray)),
            ["InDesign.LoadConditions"] = new(("LoadConditionSets", ObjectParamKind.OptionalBool)),
            ["InDesign.Package"] = new(
        ("IncludeIdml", ObjectParamKind.OptionalBool),
        ("IncludePdf", ObjectParamKind.OptionalBool),
        ("UseDocumentHyphenationExceptionsOnly", ObjectParamKind.OptionalBool)),
            ["InDesign.Preflight"] = new(("To", ObjectParamKind.OptionalString)),
            ["InDesign.Close"] = new(("SavingIn", ObjectParamKind.OptionalString)),
            ["InDesign.Document.CreateTOC"] = new ObjectMethodTransform(("PlacePoint", ObjectParamKind.DoubleArray)).WithReturnObjects("Story"),
            ["InDesign.Document.Align"] = new ObjectMethodTransform().WithEnums(("AlignDistributeBounds", "idAlignDistributeBounds")),
            ["InDesign.Document.Distribute"] = new ObjectMethodTransform(("UseDistributeMeasurement", ObjectParamKind.OptionalBool)).WithEnums(("AlignDistributeBounds", "idAlignDistributeBounds")),
            ["InDesign.Document.CreateFromMathML"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InDesign.Document.Save"] = new(("To", ObjectParamKind.OptionalString)),
            ["InDesign.Document.ExportPageItemsToSnippet"] = new(("PageItemIds", ObjectParamKind.IntArray)),
            ["InDesign.Document.SaveACopy"] = new(("To", ObjectParamKind.OptionalString)),
            ["InDesign.Book.Save"] = new(("To", ObjectParamKind.OptionalString)),
            ["InDesign.Book.Export"] = new(("To", ObjectParamKind.OptionalString)),
            ["InDesign.ColorGroups.Add"] = new(("Name", ObjectParamKind.OptionalString), ("SwatchList", ObjectParamKind.ObjectArray)),
            ["InDesign.NumberingLists.Add"] = new(("ContinueNumbersAcrossStories", ObjectParamKind.OptionalBool), ("ContinueNumbersAcrossDocuments", ObjectParamKind.OptionalBool)),
            ["InDesign.Articles.Add"] = new(("Name", ObjectParamKind.OptionalString), ("ArticleExportStatus", ObjectParamKind.OptionalBool)),

            // ================= INCOPY =================
            ["InCopy.ConvertToTable"] = new(("ColumnSeparator", ObjectParamKind.OptionalString), ("RowSeparator", ObjectParamKind.OptionalString)),
            ["InCopy.Text.CreateOutlines"] = new ObjectMethodTransform().WithReturnObjects("PageItem"),
            ["InCopy.TransformValuesOf"] = new ObjectMethodTransform().WithReturnObjects("TransformationMatrix"),
            ["InCopy.Cell.Unmerge"] = new ObjectMethodTransform().WithReturnObjects("Cell"),
            ["InCopy.XMLElement.Validate"] = new ObjectMethodTransform().WithReturnObjects("ValidationError"),
            ["InCopy.TextVariable.ConvertToText"] = new ObjectMethodTransform().WithReturnObjects("Text"),
            ["InCopy.FindText"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.ChangeText"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.FindGrep"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.ChangeGrep"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.FindGlyph"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.ChangeGlyph"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.FindTransliterate"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.ChangeTransliterate"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("Text"),
            ["InCopy.FindHyperlinks"] = new ObjectMethodTransform().WithEnums(("SortOrder", "idRangeSortOrder")).WithReturnObjects("Hyperlink"),
            ["InCopy.CreateTextFragmentLink"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InCopy.FindObject"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("PageItem"),
            ["InCopy.ChangeObject"] = new ObjectMethodTransform(("ReverseOrder", ObjectParamKind.OptionalBool)).WithReturnObjects("PageItem"),
            ["InCopy.ConvertShape"] = new(("NumberOfSides", ObjectParamKind.OptionalInt)),
            ["InCopy.Transform"] = new(("ReplacingCurrent", ObjectParamKind.OptionalBool)),
            ["InCopy.RedefineScaling"] = new(("To", ObjectParamKind.DoubleArray)),
            ["InCopy.Resize"] = new(("Values", ObjectParamKind.DoubleArray)),
            ["InCopy.Reframe"] = new(("OpposingCorners", ObjectParamKind.ObjectArray)),
            ["InCopy.TransformationMatrix.ChangeCoordinates"] = new(ObjectParamKind.DoubleArray, ("Point", ObjectParamKind.DoubleArray)),
            ["InCopy.TransformationMatrices.Add"] = new(("MatrixValues", ObjectParamKind.DoubleArray)),
            ["InCopy.AddException"] = new(("AddedExceptions", ObjectParamKind.StringArray)),
            ["InCopy.RemoveException"] = new(("RemovedExceptions", ObjectParamKind.StringArray)),
            ["InCopy.AddWord"] = new(("AddedWords", ObjectParamKind.StringArray)),
            ["InCopy.RemoveWord"] = new(("RemovedWords", ObjectParamKind.StringArray)),
            ["InCopy.MathObjects.Add"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InCopy.Relink"] = new(("To", ObjectParamKind.OptionalString)),
            ["InCopy.Unembed"] = new(("To", ObjectParamKind.OptionalString)),
            ["InCopy.RelinkTextFragmentLink"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InCopy.ConvertToText"] = new(("ColumnSeparator", ObjectParamKind.OptionalString), ("RowSeparator", ObjectParamKind.OptionalString)),
            ["InCopy.PlaceIntoInlineFrame"] = new(("Dimensions", ObjectParamKind.DoubleArray)),
            ["InCopy.SetContent"] = new(("RelativeBasePath", ObjectParamKind.OptionalString)),
            ["InCopy.EvaluateXPathExpression"] = new ObjectMethodTransform(("PrefixMappingTable", ObjectParamKind.ObjectArray)).WithReturnObjects("XMLItem"),
            ["InCopy.XMLTags.Add"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InCopy.InsertAnchoredObject"] = new ObjectMethodTransform().WithEnums(("AnchoredPosition", "idAnchorPosition")),
            ["InCopy.ScriptMenuActions.Add"] = new(("Title", ObjectParamKind.OptionalString)),
            ["InCopy.CrossReferenceFormats.Add"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InCopy.BuildingBlocks.Add"] = new(("CustomText", ObjectParamKind.OptionalString)),
            ["InCopy.Application.DumpFromMemoryMark"] = new(("From", ObjectParamKind.OptionalInt)),
            ["InCopy.Application.DumpBetweenMemoryMarks"] = new(("From", ObjectParamKind.OptionalInt), ("To", ObjectParamKind.OptionalInt)),
            ["InCopy.Application.CreateCollection"] = new(("Objects", ObjectParamKind.ObjectArray)),
            ["InCopy.Application.ApplyShortcutSet"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InCopy.Application.ApplyWorkspace"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InCopy.Application.ApplyMenuCustomization"] = new(("Name", ObjectParamKind.OptionalString)),
            ["InCopy.Application.DoScript"] = new(("WithArguments", ObjectParamKind.ObjectArray)),
            ["InCopy.Application.GenerateIDMLSchema"] = new(("PackageFormat", ObjectParamKind.OptionalBool)),
            ["InCopy.Application.FindKeyStrings"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.StringArray),
            ["InCopy.PrintOut"] = new(("PrintDialog", ObjectParamKind.OptionalBool)),
            ["InCopy.ColorTransform"] = new(ObjectParamKind.DoubleArray, ("ColorValue", ObjectParamKind.DoubleArray)),
            ["InCopy.LoadConditions"] = new(("LoadConditionSets", ObjectParamKind.OptionalBool)),
            ["InCopy.Close"] = new(("SavingIn", ObjectParamKind.OptionalString)),
            ["InCopy.Document.CreateFromMathML"] = new(("PlacePoint", ObjectParamKind.DoubleArray)),
            ["InCopy.Document.Save"] = new(("To", ObjectParamKind.OptionalString)),
            ["InCopy.Document.ExportPageItemsToSnippet"] = new(("PageItemIds", ObjectParamKind.IntArray)),
            ["InCopy.Document.SaveACopy"] = new(("To", ObjectParamKind.OptionalString)),
            ["InCopy.ColorGroups.Add"] = new(("Name", ObjectParamKind.OptionalString), ("SwatchList", ObjectParamKind.ObjectArray)),
            ["InCopy.NumberingLists.Add"] = new(("ContinueNumbersAcrossStories", ObjectParamKind.OptionalBool), ("ContinueNumbersAcrossDocuments", ObjectParamKind.OptionalBool)),

            // ================= ACROBAT / AFORMAUTLib / ACROPDFLib / PDFMAKER / DSOFramer =================
            ["Acrobat.CWordDocumentsProxy.Open"] = new(
        ("FileName", ObjectParamKind.OptionalString),
        ("ConfirmConversions", ObjectParamKind.OptionalBool),
        ("readOnly", ObjectParamKind.OptionalBool),
        ("AddToRecentFiles", ObjectParamKind.OptionalBool),
        ("PasswordDocument", ObjectParamKind.OptionalString),
        ("PasswordTemplate", ObjectParamKind.OptionalString),
        ("Revert", ObjectParamKind.OptionalBool),
        ("WritePasswordDocument", ObjectParamKind.OptionalString),
        ("WritePasswordTemplate", ObjectParamKind.OptionalString),
        ("Encoding", ObjectParamKind.OptionalInt),
        ("Visible", ObjectParamKind.OptionalBool)),
            ["Acrobat.WordDocumentsProxy.Open"] = new(
        ("FileName", ObjectParamKind.OptionalString),
        ("ConfirmConversions", ObjectParamKind.OptionalBool),
        ("readOnly", ObjectParamKind.OptionalBool),
        ("AddToRecentFiles", ObjectParamKind.OptionalBool),
        ("PasswordDocument", ObjectParamKind.OptionalString),
        ("PasswordTemplate", ObjectParamKind.OptionalString),
        ("Revert", ObjectParamKind.OptionalBool),
        ("WritePasswordDocument", ObjectParamKind.OptionalString),
        ("WritePasswordTemplate", ObjectParamKind.OptionalString),
        ("Encoding", ObjectParamKind.OptionalInt),
        ("Visible", ObjectParamKind.OptionalBool)),
            ["Acrobat.CExcelWorkbooksProxy.Open"] = new(
        ("UpdateLinks", ObjectParamKind.OptionalInt),
        ("readOnly", ObjectParamKind.OptionalBool),
        ("Password", ObjectParamKind.OptionalString),
        ("WriteResPassword", ObjectParamKind.OptionalString),
        ("IgnoreReadOnlyRecommended", ObjectParamKind.OptionalBool),
        ("Delimiter", ObjectParamKind.OptionalString),
        ("Editable", ObjectParamKind.OptionalBool),
        ("Notify", ObjectParamKind.OptionalBool),
        ("Converter", ObjectParamKind.OptionalInt),
        ("AddToMru", ObjectParamKind.OptionalBool)),
            ["Acrobat.ExcelWorkbooksProxy.Open"] = new(
        ("UpdateLinks", ObjectParamKind.OptionalInt),
        ("readOnly", ObjectParamKind.OptionalBool),
        ("Password", ObjectParamKind.OptionalString),
        ("WriteResPassword", ObjectParamKind.OptionalString),
        ("IgnoreReadOnlyRecommended", ObjectParamKind.OptionalBool),
        ("Delimiter", ObjectParamKind.OptionalString),
        ("Editable", ObjectParamKind.OptionalBool),
        ("Notify", ObjectParamKind.OptionalBool),
        ("Converter", ObjectParamKind.OptionalInt),
        ("AddToMru", ObjectParamKind.OptionalBool)),

            ["AcroPDFLib.AcroAXDocShim.GetVersions"] = new ObjectMethodTransform().WithReturn(ObjectParamKind.OptionalString),
            ["AcroPDFLib.postMessage"] = new(("strArray", ObjectParamKind.StringVariantArray)),
            ["AcroPDFLib.execCommand"] = new(("strArray", ObjectParamKind.StringVariantArray)),
            ["AcroPDFLib.ViewDocument"] = new(("varProgID", ObjectParamKind.OptionalString)),
            ["AcroPDFLib.ViewDocument2"] = new(("varProgID", ObjectParamKind.OptionalString)),
            ["AcroPDFLib.ViewDocument3"] = new(("varProgID", ObjectParamKind.OptionalString)),
            ["AcroPDFLib.CheckoutDocumentPrompt"] = new(("varProgID", ObjectParamKind.OptionalString)),
            ["AcroPDFLib.EditDocument"] = new(("varProgID", ObjectParamKind.OptionalString)),
            ["AcroPDFLib.EditDocument2"] = new(("varProgID", ObjectParamKind.OptionalString)),
            ["AcroPDFLib.EditDocument3"] = new(("varProgID", ObjectParamKind.OptionalString)),
            ["AcroPDFLib.ViewInExcel"] = new(("varProgID", ObjectParamKind.OptionalString)),

            ["AFORMAUTLib.ExportAsFDF"] = new(("arrFields", ObjectParamKind.StringArray)),
            ["AFORMAUTLib.ExportAsHtml"] = new(("arrFields", ObjectParamKind.StringArray)),
            ["AFORMAUTLib.SetExportValues"] = new(("arrExportVal", ObjectParamKind.StringArray)),
            ["AFORMAUTLib.SetSubmitFormAction"] = new(("arrFields", ObjectParamKind.StringArray)),
            ["AFORMAUTLib.SetResetFormAction"] = new(("arrFields", ObjectParamKind.StringArray)),
            ["AFORMAUTLib.PopulateListOrComboBox"] = new(("arrItems", ObjectParamKind.StringArray), ("arrExportVal", ObjectParamKind.StringArray)),

            ["AdobePDFMakerX.GetStringHasNonRecognizedChars"] = new(("str", ObjectParamKind.OptionalString)),
            ["AdobePDFMakerX.PDFConversionProg.Launch"] = new(("pvarFileList", ObjectParamKind.StringArray)),

            ["PDFMAKERAPILib.GetAvailableSettingsFiles"] = new(("settingsFiles", ObjectParamKind.StringArray)),
            ["PDFMAKERAPILib.CreatePDF"] = new(("bConvertSilent", ObjectParamKind.OptionalBool), ("bShowProgress", ObjectParamKind.OptionalBool), ("bConvertAsync", ObjectParamKind.OptionalBool)),
            ["PDFMAKERAPILib.CreatePDFFromObject"] = new(("bConvertSilent", ObjectParamKind.OptionalBool), ("bShowProgress", ObjectParamKind.OptionalBool), ("bConvertAsync", ObjectParamKind.OptionalBool)),
            ["PDFMAKERAPILib.CreatePDFFromConfigXML"] = new(("bConvertSilent", ObjectParamKind.OptionalBool), ("bShowProgress", ObjectParamKind.OptionalBool), ("bConvertAsync", ObjectParamKind.OptionalBool)),

            ["SendAsLinkX.getFileNamesForDirectADCAttchment"] = new(("stringArray", ObjectParamKind.StringArray)),
            ["VISIOPDFMAKERLib.CreatePDF"] = new(("bConvertSilent", ObjectParamKind.OptionalBool)),

            ["DSOFramer.Open"] = new(
        ("ReadOnly", ObjectParamKind.OptionalBool),
        ("ProgId", ObjectParamKind.OptionalString),
        ("WebUsername", ObjectParamKind.OptionalString),
        ("WebPassword", ObjectParamKind.OptionalString)),
            ["DSOFramer.Save"] = new(
        ("OverwriteExisting", ObjectParamKind.OptionalBool),
        ("WebUsername", ObjectParamKind.OptionalString),
        ("WebPassword", ObjectParamKind.OptionalString)),
            ["DSOFramer._PrintOutOld"] = new(("PromptToSelectPrinter", ObjectParamKind.OptionalBool)),
            ["DSOFramer.PrintOut"] = new(
        ("PromptUser", ObjectParamKind.OptionalBool),
        ("PrinterName", ObjectParamKind.OptionalString),
        ("Copies", ObjectParamKind.OptionalInt),
        ("FromPage", ObjectParamKind.OptionalInt),
        ("ToPage", ObjectParamKind.OptionalInt),
        ("OutputFile", ObjectParamKind.OptionalString))
        },

        ["MSForms"] = new(StringComparer.OrdinalIgnoreCase) {
            ["AddItem"] = new(("pvargIndex", ObjectParamKind.OptionalInt)),
            ["RemoveItem"] = new(("pvargIndex", ObjectParamKind.OptionalInt)),
            ["Selected"] = new(("pvargIndex", ObjectParamKind.OptionalInt)),
            ["Control.Move"] = new(("Layout", ObjectParamKind.OptionalBool)),
            ["Control.ZOrder"] = new ObjectMethodTransform().WithEnums(("zPosition", "fmZOrder")),
            ["Controls.Add"] = new(("Name", ObjectParamKind.OptionalString), ("Visible", ObjectParamKind.OptionalBool)),
            ["Pages.Add"] = new(("bstrName", ObjectParamKind.OptionalString), ("bstrCaption", ObjectParamKind.OptionalString), ("lIndex", ObjectParamKind.OptionalInt)),
            ["Tabs.Add"] = new(("bstrName", ObjectParamKind.OptionalString), ("bstrCaption", ObjectParamKind.OptionalString), ("lIndex", ObjectParamKind.OptionalInt)),
            ["StartDrag"] = new ObjectMethodTransform().WithEnums(("OKEffect", "fmDropEffect")),
            ["Scroll"] = new ObjectMethodTransform().WithEnums(("xAction", "fmScrollAction"), ("yAction", "fmScrollAction")),

        },
    };

    private static readonly ObjectOverrideRegistry ObjectOverrides = new(ObjectTransformsByApp);

    private static bool IsTargetObjectParamType(string typeName) {
        string trimmed = typeName.TrimEnd('?');
        return trimmed is "object"
            or "object[]"
            or "System.Object"
            or "System.Object[]"
            or "global::System.Object"
            or "global::System.Object[]";
    }

    private static bool IsTargetReturnType(string typeName) {
        string trimmed = typeName.Trim().TrimEnd('?');
        if (trimmed.StartsWith("global::", StringComparison.Ordinal))
            trimmed = trimmed[8..];

        if (trimmed is "object" or "object[]" or "System.Object" or "System.Object[]")
            return true;

        int angleIdx = trimmed.IndexOf('<');
        if (angleIdx >= 0 && trimmed.EndsWith(">", StringComparison.Ordinal)) {
            string outer = GetSimpleTypeName(trimmed[..angleIdx]);
            string inner = trimmed[(angleIdx + 1)..^1].Trim().TrimEnd('?');
            if (inner.StartsWith("global::", StringComparison.Ordinal))
                inner = inner[8..];

            if (outer is "ICollection" or "IReadOnlyCollection" or "IEnumerable" or "IList" or "List" or "ComProxies" or "Objects") {
                return inner is "object" or "System.Object" ||
                       (outer is "ComProxies" or "Objects" && GetSimpleTypeName(inner) == "ComProxy");
            }
            return false;
        }

        return GetSimpleTypeName(trimmed) is "ComProxies" or "Objects";
    }

    private static string GetSimpleTypeName(string typeName) {
        int lastDot = typeName.LastIndexOf('.');
        return lastDot >= 0 ? typeName[(lastDot + 1)..] : typeName;
    }

    internal static void ClearWrapperLog() {
        _loggedObjectParamMethods.Clear();
        _orderedObjectParamMethods.Clear();
    }

    internal static void WriteWrapperLog(string logPathName) {
        using TextWriter writer = File.CreateText(logPathName);
        writer.WriteLine("// Unique method implementations with object / object[] parameters or object / object-collection / ComProxies / Objects return types (with or without modifiers)");
        writer.WriteLine("");
        foreach (string entry in _orderedObjectParamMethods)
            writer.WriteLine(entry);
    }


    private void LogObjectParamMethod(string? typeLibName, string methodImplementation, string typeName) {
        string normalized = UnindentFourSpaces(methodImplementation).TrimEnd();
        string scope = string.IsNullOrEmpty(typeLibName) ? typeName : $"{typeLibName}.{typeName}";
        string dedupKey = $"{typeLibName ?? ""}|{normalized}";
        if (!_loggedObjectParamMethods.Add(dedupKey))
            return;
        string entry = $"// {scope}{Environment.NewLine}{normalized}";
        _orderedObjectParamMethods.Add(entry);
    }

    private string? GetTransformAppKey(string? typeLibName) =>
        ApplicationProfileResolver.Resolve(typeLibName, AdapterClassName, RootNamespace);

    private bool TryGetObjectTransform(string? typeLibName, string typeName, string methodName, out ObjectMethodTransform transform) =>
        ObjectOverrides.TryResolve(GetTransformAppKey(typeLibName), typeLibName, AdapterClassName,
            typeName, methodName, out transform);

    private bool IsKnownEnumType(string enumType) {
        string noGlobal = enumType.StartsWith("global::", StringComparison.Ordinal)
            ? enumType[8..]
            : enumType;
        return KnownEnums.Contains(noGlobal)
            || KnownExternalEnums.Contains(noGlobal)
            || KnownExternalEnums.Contains(enumType);
    }

    private bool TryGetObjectReturnTypeOverride(string? typeLibName, string typeName, string methodName, out string returnType) {
        returnType = null!;
        if (!TryGetObjectTransform(typeLibName, typeName, methodName, out var transform) || transform.ReturnKind is null)
            return false;

        string? customType = string.IsNullOrWhiteSpace(transform.ReturnType)
            ? null
            : GetCanonicalTypeName(transform.ReturnType.Trim());

        returnType = transform.ReturnKind.Value switch {
            ObjectParamKind.DoubleArray => "double[]",
            ObjectParamKind.ShortArray => "short[]",
            ObjectParamKind.IntArray => "int[]",
            ObjectParamKind.StringArray => "string[]",
            ObjectParamKind.ObjectArray => "object[]",
            ObjectParamKind.DispatchArray => "object[]",
            ObjectParamKind.OptionalString => "string",
            ObjectParamKind.OptionalBool => "bool",
            ObjectParamKind.OptionalInt => "int",
            ObjectParamKind.OptionalEnum when customType is not null && IsKnownEnumType(customType) => customType,
            ObjectParamKind.Wrapper when customType is not null => customType,
            ObjectParamKind.WrapperArray when customType is not null => $"{customType}[]",
            ObjectParamKind.ComProxies when customType is not null => $"ComProxies<{customType}>",
            ObjectParamKind.Objects when customType is not null => $"Objects<{customType}>",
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
            if (spec.TypeName is not null && (KnownEnums.Contains(spec.TypeName) || KnownExternalEnums.Contains(spec.TypeName))) {
                string qualified = QualifyType(spec.TypeName);
                return isByRef ? qualified : $"{qualified}?";
            }
            return "object";
        }
        if (spec.Kind == ObjectParamKind.Wrapper)
            return QualifyType(spec.TypeName!);

        if (isByRef) {
            return spec.Kind switch {
                ObjectParamKind.DoubleArray => "double[]",
                ObjectParamKind.ShortArray => "short[]",
                ObjectParamKind.IntArray => "int[]",
                ObjectParamKind.StringArray => "string[]",
                ObjectParamKind.StringVariantArray => "string[]",
                ObjectParamKind.ObjectArray => "object[]",
                ObjectParamKind.DispatchArray => "object[]",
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
            ObjectParamKind.DispatchArray => "global::System.Collections.Generic.IReadOnlyCollection<object>",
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
            return spec.TypeName is not null && (KnownEnums.Contains(spec.TypeName) || KnownExternalEnums.Contains(spec.TypeName))
                ? $"({pName}.HasValue ? (object){pName}.Value : global::System.Type.Missing)"
                : pName;
        }
        if (spec.Kind == ObjectParamKind.Wrapper)
            return $"({pName} is null ? (object)global::System.Type.Missing : global::{RootNamespace}.ComProxy.UnwrapInterface({pName}))";

        return spec.Kind switch {
            ObjectParamKind.DoubleArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as double[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.ShortArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as short[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.IntArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as int[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.StringArray => $"({pName} is null ? (object)global::System.Type.Missing : ({pName} as string[] ?? global::System.Linq.Enumerable.ToArray({pName})))",
            ObjectParamKind.StringVariantArray => $"({pName} is null ? (object)global::System.Type.Missing : new ComVariantArray(global::System.Linq.Enumerable.ToArray<object>({pName})))",
            ObjectParamKind.ObjectArray => $"({pName} is null ? (object)global::System.Type.Missing : new ComVariantArray(global::System.Linq.Enumerable.ToArray<object>({pName})))",
            ObjectParamKind.DispatchArray => $"({pName} is null ? (object)global::System.Type.Missing : global::System.Linq.Enumerable.ToArray<object>({pName}))",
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
            return spec.TypeName is not null && (KnownEnums.Contains(spec.TypeName) || KnownExternalEnums.Contains(spec.TypeName))
                ? $"{pName} = UnwrapOutValue<{QualifyType(spec.TypeName)}>({argsLocal}[{index}], \"{fnComName}\");"
                : $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]);";
        }
        if (spec.Kind == ObjectParamKind.Wrapper)
            return $"{pName} = Wrap<{QualifyType(spec.TypeName!)}>({argsLocal}[{index}]);";

        return spec.Kind switch {
            ObjectParamKind.DoubleArray => $"{pName} = UnwrapOutArray<double>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.ShortArray => $"{pName} = UnwrapOutArray<short>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.IntArray => $"{pName} = UnwrapOutArray<int>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.StringArray => $"{pName} = UnwrapOutArray<string>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.StringVariantArray => $"{pName} = UnwrapOutArray<string>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.ObjectArray => $"{pName} = UnwrapOutArray<object>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.DispatchArray => $"{pName} = UnwrapOutArray<object>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.DoubleMatrix => $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]) as double[,];",
            ObjectParamKind.FloatMatrix => $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]) as float[,];",
            ObjectParamKind.OptionalString => $"{pName} = UnwrapOutString({argsLocal}[{index}]);",
            ObjectParamKind.OptionalBool => $"{pName} = UnwrapOutValue<bool>({argsLocal}[{index}], \"{fnComName}\");",
            ObjectParamKind.OptionalInt => $"{pName} = UnwrapOutValue<int>({argsLocal}[{index}], \"{fnComName}\");",
            _ => $"{pName} = UnwrapOutDynamic({argsLocal}[{index}]);"
        };
    }
}