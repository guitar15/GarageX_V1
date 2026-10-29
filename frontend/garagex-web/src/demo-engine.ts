/** File role: Pure synthetic business-flow state machine; does not call transaction APIs. */
// shortcut: fixed guided scenarios only; implement owner services and persistence before accepting live transactions.
// Synthetic, in-memory training scenarios. Never import the API client or persist this state.
export type DemoText = [string,string];
export type DemoState = Record<string,number|string|boolean>;
export type DemoStep = {id:string;module:string;title:DemoText;actor:string;detail:DemoText;apply:(s:DemoState)=>void};
export type DemoFlow = {id:string;title:DemoText;initial:DemoState;steps:DemoStep[]};
export type DemoRun = {state:DemoState;index:number;history:{id:string;actor:string;at:string}[]};
/** Read a numeric metric from synthetic state, defaulting absent values to zero. */
export const number=(s:DemoState,k:string)=>Number(s[k]??0);
/** Reject a demo transition when its sample prerequisites are missing. */
const requireDemo=(condition:boolean)=>{if(!condition)throw new Error('DEMO_PREREQUISITE');};
/** Describe one synthetic step and the state change it applies. */
const step=(id:string,module:string,title:DemoText,actor:string,detail:DemoText,apply:DemoStep['apply']):DemoStep=>({id,module,title,actor,detail,apply});
/** Keep sample currency calculations in integer minor units. */
const moneyRound=(value:number)=>Math.round(value);
/** Add a sample receipt to quantity and stock-value metrics. */
const receive=(s:DemoState,quantity:number,cents:number)=>{
 requireDemo(s.poApproved===true&&number(s,'received')+quantity<=15);
 s.received=number(s,'received')+quantity;s.stock=number(s,'stock')+quantity;s.stockValue=number(s,'stockValue')+cents;
 s.payable=number(s,'payable')+cents;s.average=moneyRound(number(s,'stockValue')/number(s,'stock'));
};
/** Allocate part of a sample receipt without exceeding its open amount. */
const allocate=(s:DemoState,amount:number)=>{
 requireDemo(amount<=number(s,'cash')-number(s,'allocated')&&amount<=number(s,'bill')-number(s,'credit')-number(s,'allocated'));
 s.allocated=number(s,'allocated')+amount;
};
export const coreFlow:DemoFlow={id:'core',title:['วงจรธุรกิจเชื่อมกัน','Connected business scenario'],initial:{
 policy:'Draft',work:'Draft',stock:0,stockValue:0,stockB:0,stockBValue:0,transit:0,transitValue:0,reserved:0,held:0,used:0,jobCost:0,loss:0,average:0,received:0,payable:0,bill:0,credit:0,cash:0,allocated:0,refundReserved:0,refunded:0,revenue:0,tax:0,qcAttempts:0,closed:false
},steps:[
 step('policy-submit','approvals',['ส่งนโยบายตัวอย่าง','Submit example policy'],'AUTHOR-DEMO',['MWA แยกบริษัท/คลัง/สินค้า · THB · ข้อมูลทดสอบ','MWA by company/warehouse/item · THB · test data'],s=>{s.policy='Submitted';s.policyAuthor='AUTHOR-DEMO';}),
 step('policy-approve','approvals',['อนุมัตินโยบายตัวอย่าง','Approve example policy'],'APPROVER-DEMO',['ผู้อนุมัติสมมติแยกจากผู้จัดทำ ไม่ใช่สิทธิ์จริง','Fictional approver differs from the author; no real grants'],s=>{requireDemo(s.policy==='Submitted'&&s.policyAuthor!=='APPROVER-DEMO');s.policy='Approved';}),
 step('policy-publish','service',['เผยแพร่และเลือกรุ่นราคา','Publish and select price revision'],'AUTHOR-DEMO',['รุ่น DEMO-1 มีผลในวันที่จำลอง 19 ต.ค. 2026 ราคา 1,000 บาท ภาษีทดสอบ 10%','DEMO-1 effective on simulated 19 Oct 2026; price 1,000, arbitrary test tax 10%'],s=>{requireDemo(s.policy==='Approved');s.policy='Published';s.priceRevision='DEMO-1';s.unitPrice=100000;s.taxRate=10;}),
 step('po-create','purchasing',['สร้าง PO ตัวอย่าง 15 ชิ้น','Create sample PO for 15 units'],'BUYER-DEMO',['สองรายการสินค้าเดียวกัน: 10 × 300 และ 5 × 360 = 4,800 บาท','Two lines of the same item: 10 × 300 and 5 × 360 = 4,800'],s=>{requireDemo(s.policy==='Published');s.po='PO-DEMO-001';}),
 step('po-approve','purchasing',['อนุมัติ PO','Approve PO'],'APPROVER-DEMO',['อนุมัติรายการและจำนวนในชุดทดสอบ','Approve sample lines and quantities'],s=>{requireDemo(s.po==='PO-DEMO-001');s.poApproved=true;}),
 step('arrival','purchasing',['รับของมาถึงเข้าพื้นที่รอตรวจ','Record arrival in inspection area'],'STORE-DEMO',['ของมาถึง 10 ชิ้น ยังไม่เพิ่มพร้อมเบิก','10 units arrive; available stock does not increase'],s=>{requireDemo(s.poApproved===true);s.quarantine=10;}),
 step('receive-first','purchasing',['ตรวจรับผ่าน 10 ชิ้น','Accept first 10 units'],'STORE-DEMO',['รับบางส่วน 3,000 บาท ค้างรับ 5 ชิ้น','Partial receipt value 3,000; 5 units outstanding'],s=>{requireDemo(s.quarantine===10);receive(s,10,300000);s.quarantine=0;}),
 step('receive-second','purchasing',['ตรวจรับผ่านอีก 5 ชิ้น','Accept remaining 5 units'],'STORE-DEMO',['รับเพิ่ม 1,800 บาท เฉลี่ยใหม่ (3,000+1,800)/15 = 320','Receive value 1,800; new average (3,000+1,800)/15 = 320'],s=>receive(s,5,180000)),
 step('supplier-return','purchasing',['คืนผู้ขาย 1 ชิ้น ขอทดแทน','Return one unit for replacement'],'STORE-DEMO',['อ้างใบรับครั้งที่ 2 ที่ต้นทุน 360 เปิดค้างรับทดแทน 1 ชิ้น ไม่ใช่คืนเงิน','Reference second receipt cost 360; reopen 1 replacement unit, no cash refund'],s=>{requireDemo(s.stock===15);s.stock=14;s.stockValue=444000;s.received=14;s.supplierReplacement=1;s.supplierClaim=36000;s.average=moneyRound(444000/14);}),
 step('supplier-replace','purchasing',['รับสินค้าทดแทน 1 ชิ้น','Receive one replacement unit'],'STORE-DEMO',['ปิดเคลมทดแทน เพิ่มกลับที่มูลค่าอ้างอิงเดิม ไม่เพิ่มเจ้าหนี้ซ้ำ','Resolve replacement claim at original value; no second payable'],s=>{requireDemo(s.supplierReplacement===1);s.stock=15;s.stockValue=480000;s.received=15;s.supplierReplacement=0;s.supplierClaim=0;s.average=32000;}),
 step('work-receive','workorders',['รับรถและตรวจอาการ','Receive vehicle and diagnose'],'ADVISOR-DEMO',['รถ DEMO-CAR ลูกค้า DEMO-CUSTOMER ข้อมูลสมมติทั้งหมด','DEMO-CAR and DEMO-CUSTOMER are fictional'],s=>{s.work='Diagnosing';s.complaint='DEMO: inspection and filter service';}),
 step('quote','workorders',['สร้างใบเสนอราคารุ่น 1','Create quotation revision 1'],'ADVISOR-DEMO',['ค่าบริการรวมอะไหล่ตัวอย่าง ฐาน 1,000 + ภาษีทดสอบ 100','Example service includes parts: base 1,000 + test tax 100'],s=>{requireDemo(s.policy==='Published');s.work='AwaitingCustomerApproval';s.quoteRevision=1;s.quotePolicy=s.priceRevision;s.quoteTotal=110000;}),
 step('customer-approve','workorders',['บันทึกอนุมัติรายการรุ่น 1','Approve revision 1 lines'],'CUSTOMER-DEMO',['หลักฐานและรายการผูกกับรุ่น 1 และยอด 1,100 เท่านั้น','Sample evidence binds revision 1 and amount 1,100 only'],s=>{requireDemo(s.quoteRevision===1);s.approvedRevision=1;s.work='WaitingRepair';}),
 step('assign','workorders',['ตรวจเวลาว่างและมอบหมายช่าง','Check availability and assign technician'],'DISPATCHER-DEMO',['ใช้กะและทักษะสมมติของ TECH-DEMO สำหรับงานนี้','Use sample shift and skill for TECH-DEMO on this job'],s=>{requireDemo(s.approvedRevision===s.quoteRevision);s.technician='TECH-DEMO';s.available=true;}),
 step('reserve','inventory',['อนุมัติเบิกและจอง 3 ชิ้น','Approve requisition and reserve 3 units'],'APPROVER-DEMO',['การจองไม่ลดคงเหลือ แต่ลดพร้อมเบิก','Reservation reduces available quantity, not on-hand'],s=>{requireDemo(number(s,'stock')-number(s,'reserved')>=3&&s.approvedRevision===1);s.reserved=3;}),
 step('issue','inventory',['จ่ายอะไหล่บางส่วน 2 ชิ้น','Issue 2 reserved units'],'STORE-DEMO',['ลดคงเหลือและยอดจองพร้อมกัน ต้นทุน 640','Reduce on-hand and reservation together; cost 640'],s=>{requireDemo(s.reserved===3&&number(s,'stock')>=2);s.stock=number(s,'stock')-2;s.reserved=1;s.stockValue=number(s,'stockValue')-64000;s.held=2;s.jobCost=64000;}),
 step('start-work','workorders',['ช่างรับของและเริ่มงาน','Acknowledge parts and start repair'],'TECH-DEMO',['รับของไม่ตัดสต็อกซ้ำ ตรวจรายการอนุมัติและการมอบหมาย','Acknowledgement does not deduct stock twice; check approval and assignment'],s=>{requireDemo(s.technician==='TECH-DEMO'&&s.available===true&&s.held===2);s.work='Repairing';}),
 step('actual-work','workorders',['บันทึกงานจริง ใช้ 1 ชิ้น','Record actual work and use 1 unit'],'TECH-DEMO',['ทำจริง 60 นาที ไม่เพิ่มราคาจากชั่วโมงอัตโนมัติ','Record 60 actual minutes without automatically increasing price'],s=>{requireDemo(s.work==='Repairing'&&number(s,'held')>=1);s.held=number(s,'held')-1;s.used=1;s.actualMinutes=60;}),
 step('return-part','inventory',['ตรวจรับคืนอะไหล่ดี 1 ชิ้น','Inspect and accept 1 unused part'],'STORE-DEMO',['อ้างใบจ่ายเดิม เพิ่มกลับ 320 และลดต้นทุนงาน 320','Reference original issue; restore 320 and reduce job cost by 320'],s=>{requireDemo(s.held===1);s.held=0;s.stock=number(s,'stock')+1;s.stockValue=number(s,'stockValue')+32000;s.jobCost=32000;}),
 step('release-reservation','inventory',['ปลดจองส่วนที่ไม่ใช้ 1 ชิ้น','Release the unused reserved unit'],'APPROVER-DEMO',['ปลดจองไม่เพิ่มคงเหลือและไม่ใช่รับคืน','Release does not increase on-hand and is not a return'],s=>{requireDemo(s.reserved===1);s.reserved=0;}),
 step('qc-submit','workorders',['ส่งตรวจ QC','Submit for QC'],'TECH-DEMO',['รายการอนุมัติทำครบ อะไหล่กับช่างเป็นศูนย์','Approved work completed; no parts remain with technician'],s=>{requireDemo(s.actualMinutes===60&&s.held===0);s.work='AwaitingQC';}),
 step('qc-fail','workorders',['QC ไม่ผ่าน เก็บผลครั้งที่ 1','Fail QC and retain attempt 1'],'QC-DEMO',['ตัวอย่างตรวจพบเสียงผิดปกติ ส่งกลับแก้ไข','Example noise defect returns job to repair'],s=>{requireDemo(s.work==='AwaitingQC');s.qcAttempts=1;s.qcPassed=false;s.work='Repairing';}),
 step('rework','workorders',['แก้ไขและส่งตรวจซ้ำ','Record rework and resubmit'],'TECH-DEMO',['บันทึกงานเพิ่ม 15 นาที ไม่ทับผลตรวจครั้งก่อน','Add 15 minutes without overwriting the first inspection'],s=>{requireDemo(s.work==='Repairing');s.actualMinutes=75;s.work='AwaitingQC';}),
 step('qc-pass','workorders',['QC ผ่านครั้งที่ 2','Pass QC attempt 2'],'QC-DEMO',['พร้อมส่งมอบยังไม่ใช่ส่งมอบแล้วหรือชำระแล้ว','Ready for delivery is not delivered or paid'],s=>{requireDemo(s.work==='AwaitingQC');s.qcAttempts=2;s.qcPassed=true;s.work='ReadyForDelivery';}),
 step('bill','billing',['ออกบิลตัวอย่าง 1,100','Create example bill for 1,100'],'BILLER-DEMO',['อ้างงานและรุ่นราคาเดิม ไม่อ่านราคาใหม่มาทับ','Reference job and frozen price revision'],s=>{requireDemo(s.qcPassed===true&&s.quotePolicy==='DEMO-1');s.bill=110000;s.revenue=100000;s.tax=10000;}),
 step('tax-document','tax',['สร้างเอกสารภาษีจำลอง','Create simulated tax document'],'TAX-DEMO',['ภาษี 10% เป็นค่าทดสอบ เอกสารนี้ใช้ตามกฎหมายไม่ได้','10% is arbitrary test tax; this is not a legal document'],s=>{requireDemo(s.bill===110000);s.taxDocument='TAX-DEMO-001';s.taxSnapshot='TEST-10-PERCENT';}),
 step('pay-first','billing',['รับชำระครั้งแรก 400','Receive first payment of 400'],'CASHIER-DEMO',['เงินรับกับการจัดสรรเป็นคนละเหตุการณ์','Receipt and allocation are separate events'],s=>{requireDemo(s.bill===110000);s.cash=40000;}),
 step('allocate-first','billing',['จัดสรร 400 เข้าบิล','Allocate 400 to the bill'],'CASHIER-DEMO',['ไม่จัดสรรเกินเงินรับหรือยอดหนี้','Do not exceed receipt or outstanding balance'],s=>allocate(s,40000)),
 step('pay-second','billing',['รับชำระเพิ่ม 300','Receive another 300'],'CASHIER-DEMO',['อ้างใบรับครั้งที่ 2 แยกจากครั้งแรก','Separate second receipt reference'],s=>{s.cash=number(s,'cash')+30000;}),
 step('allocate-second','billing',['จัดสรรเพิ่ม 300','Allocate another 300'],'CASHIER-DEMO',['ยอดค้างหลังจัดสรรเหลือ 400','Outstanding balance becomes 400'],s=>allocate(s,30000)),
 step('credit-note','tax',['อนุมัติใบลดหนี้ 220','Approve credit note for 220'],'APPROVER-DEMO',['ลดฐาน 200 ภาษีสมมติ 20 ไม่คืนเงินอัตโนมัติ','Reduce base 200 and test tax 20; no automatic cash refund'],s=>{requireDemo(s.taxDocument==='TAX-DEMO-001');s.credit=22000;s.revenue=80000;s.tax=8000;s.creditNote='CN-DEMO-001';}),
 step('pay-third','billing',['รับชำระครั้งที่ 3 จำนวน 300','Receive third payment of 300'],'CASHIER-DEMO',['ยังไม่เปลี่ยนยอดหนี้จนจัดสรร','Outstanding balance changes only after allocation'],s=>{s.cash=number(s,'cash')+30000;}),
 step('allocate-third','billing',['จัดสรรเฉพาะหนี้ที่เหลือ 180','Allocate remaining debt of 180'],'CASHIER-DEMO',['เหลือเงินรับเกินที่ยังไม่จัดสรร 120','Leave 120 unallocated overpayment'],s=>allocate(s,18000)),
 step('refund-request','billing',['อนุมัติและกันยอดคืนเงิน 120','Approve and reserve refund of 120'],'APPROVER-DEMO',['กันยอดจากใบรับครั้งที่ 3 ยังไม่ถือว่าจ่ายสำเร็จ','Reserve from receipt 3; not yet a successful payout'],s=>{requireDemo(number(s,'cash')-number(s,'allocated')===12000);s.refundReserved=12000;s.refundStatus='Pending';}),
 step('refund-unknown','billing',['จำลองผลคืนเงิน Unknown','Simulate unknown refund result'],'CASHIER-DEMO',['ไม่คืนยอดกันเงินและไม่ส่งซ้ำทันที','Keep reservation and do not immediately retry payout'],s=>{requireDemo(s.refundReserved===12000);s.refundStatus='Unknown';}),
 step('refund-confirm','billing',['ตรวจพบผลเดิมสำเร็จ','Reconcile original refund as succeeded'],'CASHIER-DEMO',['อ้างคำขอเดิม ลดเงินเพียงครั้งเดียว','Resolve original request and reduce cash exactly once'],s=>{requireDemo(s.refundStatus==='Unknown');s.cash=number(s,'cash')-12000;s.refunded=12000;s.refundReserved=0;s.refundStatus='Succeeded';}),
 step('delivery','workorders',['ส่งมอบรถพร้อมหลักฐาน','Record vehicle handover'],'ADVISOR-DEMO',['ตรวจผู้รับสมมติ QC และการชำระก่อนส่งมอบ','Check sample recipient, QC and settlement before handover'],s=>{requireDemo(s.qcPassed===true&&number(s,'bill')-number(s,'credit')===s.allocated&&s.refundReserved===0);s.delivered=true;s.recipient='CUSTOMER-DEMO';s.warrantySnapshot='DEMO: 30 days from handover';}),
 step('close-work','workorders',['กระทบยอดอะไหล่และปิดงาน','Reconcile parts and close job'],'ADVISOR-DEMO',['จ่าย 2 = ใช้ 1 + คืนดี 1 ไม่มีของหรือจองค้าง','Issued 2 = used 1 + accepted return 1; nothing held or reserved'],s=>{requireDemo(s.delivered===true&&s.held===0&&s.reserved===0&&s.used===1);s.work='Closed';}),
 step('warranty','workorders',['รับและอนุมัติเคลมประกันตัวอย่าง','Register and approve sample warranty claim'],'APPROVER-DEMO',['อ้างงานเดิมและเงื่อนไข 30 วันสมมติ เปิดงานแก้ไขแยก ไม่เพิ่มลูกหนี้','Use original job and sample 30-day terms; separate rework, no new receivable'],s=>{requireDemo(s.work==='Closed');s.warrantyClaim='WARRANTY-DEMO-001 / Approved';}),
 step('transfer-dispatch','inventory',['อนุมัติและโอน 4 ชิ้นออกจากคลัง A','Approve and dispatch 4 units from A'],'STORE-DEMO',['ต้นทุน 1,280 อยู่ระหว่างทาง ยังไม่พร้อมใช้ที่ B','Value 1,280 is in transit, not available at B'],s=>{requireDemo(number(s,'stock')-number(s,'reserved')>=4);s.stock=number(s,'stock')-4;s.stockValue=number(s,'stockValue')-128000;s.transit=4;s.transitValue=128000;}),
 step('transfer-receive','inventory',['คลัง B รับครบ 4 ชิ้น','Warehouse B receives all 4 units'],'STORE-B-DEMO',['ย้ายมูลค่าระหว่างทางเข้าคลัง B ไม่สร้างการซื้อซ้ำ','Move transit value to B without a second purchase'],s=>{requireDemo(s.transit===4);s.stockB=4;s.stockBValue=128000;s.transit=0;s.transitValue=0;}),
 step('count','inventory',['ตรวจนับคลัง A ได้ 9 ชิ้น','Count 9 units in warehouse A'],'COUNTER-DEMO',['ยอดบัญชี 10 ผลต่าง -1 การนับยังไม่ปรับยอด','Book 10, variance -1; observation does not adjust stock'],s=>{requireDemo(s.stock===10);s.counted=9;s.variance=-1;}),
 step('adjust','inventory',['อนุมัติปรับลด 1 ชิ้น','Approve reduction of 1 unit'],'APPROVER-DEMO',['เหตุผลสูญหายสมมติ 320 บาท แยกจากต้นทุนงาน','Sample loss of 320, separate from job cost'],s=>{requireDemo(s.variance===-1&&s.reserved===0);s.stock=9;s.stockValue=288000;s.loss=32000;s.adjusted=true;}),
 step('post-ledger','accounting',['ลงรายการบัญชีจาก source ตัวอย่าง','Post journals from sample sources'],'ACCOUNTANT-DEMO',['เงินรับ 880 สต็อก 4,160 ต้นทุนงาน 320 สูญหาย 320 / เจ้าหนี้ 4,800 รายได้ 800 ภาษี 80','Cash 880, stock 4,160, job cost 320, loss 320 / payable 4,800, revenue 800, tax 80'],s=>{requireDemo(s.work==='Closed'&&s.adjusted===true&&s.refundStatus==='Succeeded');s.posted=true;s.debit=number(s,'cash')+number(s,'stockValue')+number(s,'stockBValue')+number(s,'jobCost')+number(s,'loss');s.creditTotal=number(s,'payable')+number(s,'revenue')+number(s,'tax');requireDemo(s.debit===s.creditTotal);}),
 step('reconcile','accounting',['กระทบยอดบัญชีย่อยและหลักฐานสมมติ','Reconcile subledgers and synthetic evidence'],'ACCOUNTANT-DEMO',['เงินรับ 880 ตรงหลักฐานสมมติ สต็อกสองคลัง 4,160 เดบิตเท่ากับเครดิต','Cash 880 matches sample evidence; stock 4,160; journals balance'],s=>{requireDemo(s.posted===true&&s.cash===88000&&number(s,'stockValue')+number(s,'stockBValue')===416000&&s.debit===s.creditTotal);s.reconciled=true;}),
 step('close-period','accounting',['อนุมัติปิดงวดจำลอง','Approve simulated period close'],'APPROVER-DEMO',['เหตุการณ์ในอนาคตสมมติ 1 พ.ย. 2026 ไม่ปิดงวดจริง เจ้าหนี้คงเหลือได้','Fictional review on 1 Nov 2026, not a real close; payable may remain'],s=>{requireDemo(s.reconciled===true&&s.refundReserved===0&&s.transit===0);s.closed=true;}),
 step('report','reports',['สรุปรายงานจากชุดทดสอบ','Summarize scenario reports'],'ANALYST-DEMO',['รายได้สุทธิ 800 ต้นทุนงาน 320 กำไรขั้นต้น 480 แยกสูญหาย 320','Net revenue 800, job cost 320, gross profit 480; separate loss 320'],s=>{requireDemo(s.closed===true);s.grossProfit=number(s,'revenue')-number(s,'jobCost');s.reportReady=true;})
]};

/** Construct a synthetic flow from its initial state and ordered steps. */
const simple=(id:string,title:DemoText,initial:DemoState,steps:DemoStep[]):DemoFlow=>({id,title,initial,steps});
export const otherFlows:DemoFlow[]=[
 simple('hr',['HR / กะ เวลา และ Payroll ตัวอย่าง','HR / shifts, time and sample payroll'],{status:'Draft',minutes:0,otMinutes:0,pay:0},[
  step('shift','hr',['จัดกะและตรวจทักษะ','Assign shift and check skill'],'DISPATCHER-DEMO',['กะตัวอย่าง 09:00–17:00 ไม่ทับวันลา','Sample 09:00–17:00 shift without leave conflict'],s=>{s.status='Scheduled';s.available=true;}),
  step('clock','hr',['ลงเวลาเข้า–ออก','Record clock-in and clock-out'],'TECH-DEMO',['ตัวอย่างเวลาทำงานปกติ 480 นาที แยกจากชั่วโมงใบงาน','480 regular minutes, separate from job time'],s=>{requireDemo(s.available===true);s.minutes=480;s.status='AttendanceRecorded';}),
  step('ot-request','hr',['ขอ OT ตัวอย่าง 60 นาที','Request 60 sample OT minutes'],'TECH-DEMO',['ยังไม่จ่ายจนอนุมัติ ค่าเงินเป็นตัวเลขสมมติ','No payout before approval; rates are fictional'],s=>{s.otMinutes=60;s.status='OTSubmitted';}),
  step('ot-approve','hr',['อนุมัติเวลา OT','Approve OT time'],'APPROVER-DEMO',['ผู้อนุมัติแยกจากช่าง','Approver is distinct from technician'],s=>{requireDemo(s.status==='OTSubmitted');s.status='OTApproved';}),
  step('payroll','hr',['คำนวณ Payroll ตัวอย่าง','Calculate sample payroll'],'PAYROLL-DEMO',['ค่าปกติสมมติ 800 + OT สมมติ 150 ไม่ใช่อัตราตามกฎหมาย','Fictional regular 800 + OT 150; not legal rates'],s=>{requireDemo(s.status==='OTApproved');s.pay=95000;s.status='Calculated';}),
  step('payroll-approve','hr',['อนุมัติผลตัวอย่าง','Approve sample calculation'],'APPROVER-DEMO',['ไม่มีการโอนเงินจริง','No real payout'],s=>{requireDemo(s.status==='Calculated');s.status='Approved';})]),
 simple('pos',['POS / ขาย ชำระ และคืน','POS / sale, payment and return'],{stock:5,cart:0,total:0,cash:0,refunded:0},[
  step('cart','pos',['เพิ่มสินค้า 2 ชิ้น','Add 2 items to cart'],'CASHIER-DEMO',['ชิ้นละ 100 บาท ราคาสมมติ','100 per unit, fictional price'],s=>{s.cart=2;s.total=20000;}),
  step('pos-reserve','pos',['จองจากยอดพร้อมใช้','Reserve available stock'],'CASHIER-DEMO',['ยังไม่ตัดสต็อก','On-hand is unchanged'],s=>{requireDemo(number(s,'stock')>=number(s,'cart'));s.reserved=2;}),
  step('pos-pay','pos',['ยืนยันรับเงินตัวอย่าง','Confirm sample payment'],'CASHIER-DEMO',['ตัดสต็อกและปลดจองเพียงครั้งเดียว','Deduct stock and consume reservation once'],s=>{requireDemo(s.reserved===2);s.cash=20000;s.stock=3;s.reserved=0;s.sale='SALE-DEMO-001';}),
  step('pos-return','pos',['ตรวจรับคืนดี 1 ชิ้น','Inspect and accept 1 returned item'],'STORE-DEMO',['อ้างใบขายเดิม ยังไม่คืนเงิน','Reference original sale; cash refund is separate'],s=>{requireDemo(s.sale==='SALE-DEMO-001');s.stock=4;s.returnAccepted=1;}),
  step('pos-refund','pos',['อนุมัติคืนเงิน 100','Approve sample refund of 100'],'APPROVER-DEMO',['คืนได้ไม่เกินส่วนที่มีสิทธิ์จากใบขายเดิม','Refund no more than eligible original sale'],s=>{requireDemo(s.returnAccepted===1);s.cash=10000;s.refunded=10000;})]),
 simple('loyalty',['Loyalty / แต้มและวันหมดอายุ','Loyalty / points and expiry'],{points:0,earned:0,redeemed:0,restored:0,expired:0},[
  step('earn','loyalty',['รับแต้มจากรายการขายตัวอย่าง','Earn points from sample sale'],'LOYALTY-DEMO',['ได้ 10 แต้ม อ้าง source เดียว','Earn 10 points from one source'],s=>{s.points=10;s.earned=10;}),
  step('redeem','loyalty',['แลก 4 แต้ม','Redeem 4 points'],'LOYALTY-DEMO',['ไม่แลกเกินคงเหลือ','Cannot redeem more than available'],s=>{requireDemo(number(s,'points')>=4);s.points=6;s.redeemed=4;}),
  step('restore','loyalty',['คืนแต้มจากการยกเลิกบางส่วน','Restore points for partial cancellation'],'APPROVER-DEMO',['คืน 2 แต้มจาก 4 ที่เคยแลก','Restore 2 of the original 4 redeemed points'],s=>{requireDemo(s.redeemed===4);s.points=8;s.restored=2;}),
  step('expire','loyalty',['จำลองหมดอายุของแต้มคงเหลือ','Simulate remaining point expiry'],'LOYALTY-DEMO',['เหตุการณ์อนาคตสมมติ เก็บประวัติแต้มหมดอายุ','Fictional future event; retain expiry history'],s=>{s.expired=number(s,'points');s.points=0;})]),
 simple('import',['Excel Import / ตรวจและนำเข้าตัวอย่าง','Excel Import / sample validation pipeline'],{rows:3,errors:0,inserted:0,status:'NotLoaded'},[
  step('load','import',['โหลดข้อมูลแม่แบบตัวอย่าง','Load sample template rows'],'IMPORTER-DEMO',['3 แถว: ITEM-001, ITEM-001 ซ้ำ และแถวไม่มีรหัส ไม่มีอัปโหลดไฟล์จริง','3 rows: ITEM-001, duplicate ITEM-001 and blank code; no real file upload'],s=>{s.status='Loaded';}),
  step('validate','import',['ตรวจข้อมูลและแสดงข้อผิดพลาด','Validate and show errors'],'IMPORTER-DEMO',['พบรหัสซ้ำ 1 และรหัสขาด 1 บล็อกการนำเข้า','One duplicate and one missing code block import'],s=>{requireDemo(s.status==='Loaded');s.errors=2;s.status='Invalid';}),
  step('correct','import',['แก้ตัวอย่างเป็น ITEM-001/002/003','Correct sample codes to ITEM-001/002/003'],'IMPORTER-DEMO',['แก้และตรวจใหม่ก่อนยืนยัน','Correct and revalidate before confirmation'],s=>{requireDemo(s.errors===2);s.errors=0;s.status='Validated';}),
  step('commit','import',['นำเข้าในหน่วยความจำทดสอบ','Import into test memory'],'IMPORTER-DEMO',['ไม่เขียนตารางสินค้าในระบบจริง','Does not write real item tables'],s=>{requireDemo(s.errors===0&&s.status==='Validated');s.inserted=3;s.status='Completed';})]),
 simple('cms',['CMS / Preview และ Publish ตัวอย่าง','CMS / sample preview and publish'],{revision:1,status:'Draft',quota:2,used:0},[
  step('content','cms',['เตรียมเนื้อหาและโปรโมชัน','Prepare content and promotion'],'EDITOR-DEMO',['GarageX Demo · โปรโมชันสมมติ 2 สิทธิ์','GarageX Demo · fictional quota of 2'],s=>{s.title='GarageX Demo';s.status='Draft';}),
  step('preview','cms',['แสดง Preview ในพื้นที่ทดสอบ','Preview in the test workspace'],'EDITOR-DEMO',['ไม่มีการเผยแพร่ออกอินเทอร์เน็ต','Nothing is published externally'],s=>{requireDemo(s.title==='GarageX Demo');s.status='Previewed';}),
  step('publish','cms',['อนุมัติและเผยแพร่รุ่นทดสอบ','Approve and publish test revision'],'APPROVER-DEMO',['เก็บรุ่นที่เผยแพร่ ไม่แก้เนื้อหาต้นทางทับ','Keep the published revision snapshot'],s=>{requireDemo(s.status==='Previewed');s.status='Published';s.publishedRevision=1;}),
  step('promotion','cms',['ใช้โปรโมชันตัวอย่าง 1 สิทธิ์','Consume 1 sample promotion use'],'CASHIER-DEMO',['ตรวจโควตาก่อนใช้ ไม่เปลี่ยนราคาจริง','Check quota without changing real prices'],s=>{requireDemo(number(s,'used')<number(s,'quota')&&s.status==='Published');s.used=1;})]),
 simple('notifications',['Notification / คิวและส่งซ้ำ','Notifications / queue and retry'],{status:'NotQueued',attempts:0,sent:0,read:false},[
  step('queue','notifications',['สร้างแจ้งเตือนจาก source ตัวอย่าง','Queue notification for sample source'],'SYSTEM-DEMO',['อ้าง source และผู้รับสมมติ ไม่ส่งออกภายนอก','Fictional source and recipient; no external sending'],s=>{s.status='Queued';}),
  step('fail','notifications',['จำลองส่งไม่สำเร็จครั้งแรก','Simulate first delivery failure'],'SYSTEM-DEMO',['เก็บ attempt และเหตุผล','Retain attempt and failure reason'],s=>{requireDemo(s.status==='Queued');s.attempts=1;s.status='RetryPending';}),
  step('retry','notifications',['ส่งซ้ำในตัวจำลอง','Retry in the simulator'],'SYSTEM-DEMO',['สำเร็จเพียงหนึ่งข้อความ ไม่สร้างรายการซ้ำ','One simulated delivery without duplicate message'],s=>{requireDemo(s.status==='RetryPending');s.attempts=2;s.sent=1;s.status='Delivered';}),
  step('read','notifications',['ทำเครื่องหมายอ่านแล้ว','Mark as read'],'RECIPIENT-DEMO',['อ่านแจ้งเตือนไม่เท่ากับอนุมัติธุรกรรม','Reading is not transaction approval'],s=>{requireDemo(s.sent===1);s.read=true;})])
];
export const demoFlows=[coreFlow,...otherFlows];
/** Create isolated initial state for a synthetic scenario. */
export function createRun(flow:DemoFlow):DemoRun{return{state:{...flow.initial},index:0,history:[]};}
/** Apply one permitted synthetic transition to a copy of run state. */
export function runStep(flow:DemoFlow,run:DemoRun,index:number,actor:string):DemoRun{
 if(!Number.isInteger(index)||index!==run.index||!flow.steps[index])throw new Error('DEMO_SEQUENCE');
 const action=flow.steps[index];if(actor!==action.actor)throw new Error('DEMO_ACTOR');
 const next={...run.state};action.apply(next);
 for(const [key,value] of Object.entries(next))if(typeof value==='number'&&(!Number.isSafeInteger(value)||(value<0&&key!=='variance')))throw new Error('DEMO_INVARIANT');
 if(flow.id==='core'){
  requireDemo(number(next,'reserved')<=number(next,'stock'));
  requireDemo(number(next,'allocated')<=number(next,'bill')-number(next,'credit'));
  requireDemo(number(next,'allocated')+number(next,'refundReserved')<=number(next,'cash'));
 }
 return{state:next,index:index+1,history:[...run.history,{id:action.id,actor,at:new Date().toISOString()}]};
}
