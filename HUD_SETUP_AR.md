# إعداد واجهة اللعب HUD — REVO BATTLE

أُضيف المكوّن `MatchHudPresenter` لربط عناصر واجهة اللعب بحالة الجولة مباشرة.

## العناصر المطلوبة داخل Canvas
- Text لحالة الجولة.
- Text للمؤقت بصيغة MM:SS.
- Text لعدد اللاعبين الأحياء.
- Text للصحة، مع Slider اختياري لشريط الصحة.
- Text للذخيرة الحالية/الاحتياطية.
- Text لنصف قطر المنطقة الآمنة.

## خطوات الربط في Unity
1. أنشئ Canvas بنمط Screen Space - Overlay واضبط Canvas Scaler على Scale With Screen Size.
2. أضف عناصر Text وSlider المذكورة، وضعها داخل مناطق آمنة بعيدًا عن حواف الشاشات.
3. أضف `MatchHudPresenter` إلى كائن HUD.
4. اسحب مراجع MatchFlowController وMatchRoster وHealth للاعب المحلي وWeaponController للاعب المحلي وZoneController إلى حقول المكوّن.
5. اسحب عناصر Text وSlider إلى حقول HUD widgets.
6. اختبر تغيير اللغة من LocalizationService، وتأكد من تحديث الحالة والصحة والذخيرة وعدد الأحياء.

المكوّن يستخدم Unity UI (UGUI) الموجود في حزمة `com.unity.ugui`. لا ينشئ Canvas تلقائيًا ولا يفترض أسماء كائنات داخل المشهد.
