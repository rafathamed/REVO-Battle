# خطة دمج الشبكات والصوت — REVO BATTLE

تاريخ المراجعة: 2026-12-05

## الحالة الحالية
- `NetworkSessionAdapter.cs` واجهة مجردة فقط.
- `VoiceSessionAdapter.cs` واجهة مجردة فقط.
- لا توجد حزمة Photon Fusion أو Photon Voice في `Packages/manifest.json`.
- لا يوجد App ID خاص بالمشروع في المستودع.
- لذلك لا تعتبر الغرف أو اللعب الجماعي أو الصوت عبر الإنترنت جاهزة.

## إصدار SDK المرجعي
وفق وثائق Photon الرسمية التي تمت مراجعتها:
- Fusion SDK 2.1.4 Stable هو إصدار Fusion 2.1 المستقر المشار إليه في صفحة التنزيل.
- تكامل Voice مع Fusion 2.1 يُثبت من Fusion Hub > Addons > Voice.
- Voice for Fusion 2.1 يستخدم Realtime 5؛ لا تخلط حزمة Voice المخصصة لـ Fusion 2.0 مع Fusion 2.1.
- صفحة عينة Fusion Starter الحالية تتطلب Unity 6000.3.18f1 أو أحدث.

روابط الوثائق الرسمية:
- Fusion SDK & Downloads: https://doc.photonengine.com/fusion/v2/getting-started/sdk-download
- Fusion Host Mode: https://doc.photonengine.com/fusion/v2/tutorials/host-mode-basics/1-getting-started
- Network Runner: https://doc.photonengine.com/fusion/v2/manual/network-runner
- Voice for Fusion: https://doc.photonengine.com/voice/v2/getting-started/voice-for-fusion

## توافق Unity
إصدار المشروع المسجل حاليًا هو Unity 6000.3.0f1. يجب اختباره وترقيته إلى إصدار متوافق مع إصدار Fusion المختار (توضح عينات Photon الحالية 6000.3.18f1 أو أحدث) قبل استيراد SDK. لا تغيّر إصدار المشروع أو الحزم آليًا دون فتحه في Unity والتحقق من ترقية URP وInput System والمشاهد.

## قرارات معمارية مطلوبة
1. اعتماد خادم authoritative لقرارات الإصابة والضرر والذخيرة والغنائم والإقصاء والفائز.
2. اختيار Fusion Server Mode عند توفر استضافة خادم مخصصة؛ Host Mode بديل أولي لكنه يمنح المضيف سلطة وقد لا يحقق مقاومة الغش المطلوبة.
3. مزامنة Transform والحركة عبر Networked Player Objects، وعدم إرسال كل إطار كرسالة RPC.
4. تنفيذ إطلاق النار والتحقق من الإصابة على State Authority، مع lag compensation وفق إمكانيات Fusion.
5. إنشاء الغرف العامة والخاصة باستخدام Session Properties واسم/رمز غرفة فريد، مع تحقق الخادم من الحد الأقصى 10 لاعبين.
6. إعادة الاتصال: إعادة إنشاء NetworkRunner جديد بعد الانفصال أو الفشل؛ لا يُعاد استخدام Runner بعد انتهاء الجلسة.
7. ربط Voice Room بجلسة Fusion، وإنشاء Recorder/Speaker مع NetworkObject، ودعم كتم المايك والسماعة واللاعب الفردي.
8. عدم وضع App IDs أو مفاتيح خاصة أو أسرار في Git. تستخدم إعدادات محمية/متغيرات بيئة عند البناء.

## خطوات التنفيذ والاختبار
- [ ] تأكيد إصدار Unity المتوافق وتشغيل المشروع دون أخطاء.
- [ ] إنشاء Photon App من نوع Fusion 2.1 في لوحة Photon، ثم إدخال App ID محليًا.
- [ ] تنزيل/استيراد Fusion SDK الرسمي من حساب Photon، أو تثبيته عبر Fusion Hub إذا كان متاحًا.
- [ ] تثبيت Voice Addon المتوافق مع Fusion 2.1 من Fusion Hub.
- [ ] تنفيذ Adapter حقيقي لـ NetworkRunner وإنشاء/الانضمام/المغادرة.
- [ ] تنفيذ Spawn/Despawn وPlayerRef وربط اللاعب بمعرف جلسة موثوق.
- [ ] نقل حالة المباراة والمنطقة الآمنة والضرر والمخزون إلى سلطة الخادم.
- [ ] تنفيذ غرف عامة وخاصة ورموز الدعوة وإغلاق الغرفة عند بدء المباراة.
- [ ] تنفيذ الصوت المكاني والكتم والصلاحيات وإعادة الاتصال.
- [ ] اختبار 2 و5 و10 لاعبين، وفقدان الاتصال، ومغادرة المضيف، وإعادة الاتصال، ومحاولات الغش.
- [ ] قياس الاستهلاك والتأخير على Android وiOS.

## حدود هذا المستند
هذا مستند إعداد وتنفيذ وليس تكاملًا برمجيًا. تنزيل Fusion SDK يتطلب الوصول إلى Photon، كما يتطلب App ID من لوحة الحساب. لا يمكن تصنيع App ID أو ادعاء اتصال فعلي قبل استيراد SDK وبناء المشروع وتشغيل عميلين على الأقل.
