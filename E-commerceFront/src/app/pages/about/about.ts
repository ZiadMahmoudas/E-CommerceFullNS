import { Component } from '@angular/core';
interface Statistic {
  id: number;
  value: string; // القيمة الرقمية (مثل 10.5k)
  label: string; // الوصف النصي (مثل Sellers Active On Our Site)
  iconClass: string; // اسم كلاس للأيقونة (مثل أيقونة المستخدمين، الرسم البياني، إلخ)
}
interface TeamMember {
  name: string;
  title: string;
  imagePath: string; // مسار وهمي للصورة
  social: { twitter: string, instagram: string, linkedin: string };
}
interface Service {
  icon: string; // رمز الإيموجي أو اسم كلاس الأيقونة
  title: string;
  description: string;
}
@Component({
  selector: 'app-about',
  imports: [],
  templateUrl: './about.html',
  styleUrl: './about.scss'
})
export class About {
// قائمة الإحصائيات (مستندة على الصورة)
  statistics: Statistic[] = [
    { 
      id: 1, 
      value: '10.5k', 
      label: 'Sellers Active On Our Site', 
      iconClass: 'icon-users' // 👥
    },
    { 
      id: 2, 
      value: '33k', 
      label: 'Monthly Product Sale', 
      iconClass: 'icon-chart' // 📈
    },
    { 
      id: 3, 
      value: '45.5k', 
      label: 'Customer Active in Our', 
      iconClass: 'icon-checked-user' // ✅
    },
    { 
      id: 4, 
      value: '25k', 
      label: 'Annual Gross Sale in Our', 
      iconClass: 'icon-dollar' // 💲
    },
  ];

  // لتعيين البطاقة النشطة (التي ستحمر). 
  // يمكننا تعيين البطاقة الثانية (id: 2) لتكون حمراء افتراضياً كما في الصورة.
  activeCardId: number = 2; 

  constructor() { }

  ngOnInit(): void {
  }

  // الدالة التي يتم استدعاؤها عند الضغط على أي بطاقة
  setActiveCard(id: number): void {
    this.activeCardId = id;
    console.log(`Active statistic card set to ID: ${id}`);
    // يمكنك إضافة منطق آخر هنا (مثل جلب بيانات مختلفة عند تفعيل بطاقة معينة)
  }

  teamMembers: TeamMember[] = [
    { 
      name: 'Tom Cruise', 
      title: 'Founder & Chairman', 
      imagePath: 'images/Man1.webp',
      social: { twitter: '#', instagram: '#', linkedin: '#' }
    },
    { 
      name: 'Emma Watson', 
      title: 'Managing Director', 
      imagePath: 'images/Man2.webp',
      social: { twitter: '#', instagram: '#', linkedin: '#' }
    },
    { 
      name: 'Will Smith', 
      title: 'Product Designer', 
      imagePath: 'images/Man3.webp',
      social: { twitter: '#', instagram: '#', linkedin: '#' }
    }
  ];

  // قائمة خدمات الدعم (مستندة على الصورة)
  services: Service[] = [
    {
      icon: '🚚',
      title: 'FREE AND FAST DELIVERY',
      description: 'Free Delivery For All Orders Over $140'
    },
    {
      icon: '🎧',
      title: '24/7 CUSTOMER SERVICE',
      description: 'Friendly 24/7 Customer Support'
    },
    {
      icon: '🔄',
      title: 'MONEY BACK GUARANTEE',
      description: 'We Return Money Within 30 Days'
    }
  ];
}
